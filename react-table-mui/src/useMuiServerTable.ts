import type {
  FilterItem,
  FilterModel,
  PaginationModel,
  ServerTableState,
  SortModel,
  TableConfig,
} from "@csi-foxbyte/react-table";
import {
  GridLogicOperator,
  type DataGridProps,
  type GridColDef,
  type GridFilterModel,
  type GridPaginationModel,
  type GridSortModel,
} from "@mui/x-data-grid";
import { useCallback, useMemo } from "react";
import { mapFilterOperators } from "./filterOperatorMapper";

/**
 * Props returned by useMuiServerTable to spread onto DataGrid
 */
export type MuiServerTableProps<T extends object> = Pick<
  DataGridProps<T>,
  | "rows"
  | "rowCount"
  | "loading"
  | "columns"
  | "pagination"
  | "paginationMode"
  | "paginationModel"
  | "onPaginationModelChange"
  | "filterMode"
  | "filterModel"
  | "onFilterModelChange"
  | "sortingMode"
  | "sortModel"
  | "onSortModelChange"
>;

function toFilterModel(muiFilter: GridFilterModel): FilterModel {
  const items: FilterItem[] = muiFilter.items
    .filter((item) => item.field && item.operator)
    .map((item) => ({
      field: item.field,
      operator: item.operator,
      value: item.value,
    }));

  return {
    items,
    logicOperator: muiFilter.logicOperator === "or" ? "or" : "and",
    quickFilterValue: muiFilter.quickFilterValues?.join(" "),
  };
}

function toMuiFilterModel(filter: FilterModel): GridFilterModel {
  return {
    items: filter.items.map((item, index) => ({
      id: index,
      field: item.field,
      operator: item.operator,
      value: item.value,
    })),
    logicOperator:
      filter.logicOperator === "or"
        ? GridLogicOperator.Or
        : GridLogicOperator.And,
    quickFilterValues: filter.quickFilterValue
      ? filter.quickFilterValue.split(" ").filter(Boolean)
      : undefined,
  };
}

function toSortModel(muiSort: GridSortModel): SortModel | undefined {
  const firstSort = muiSort[0];
  if (!firstSort || !firstSort.sort) {
    return undefined;
  }
  return {
    field: firstSort.field,
    direction: firstSort.sort,
  };
}

function toMuiSortModel(sort: SortModel | undefined): GridSortModel {
  if (!sort) {
    return [];
  }
  return [{ field: sort.field, sort: sort.direction }];
}

function processColumn(
  column: GridColDef,
  config: TableConfig | undefined,
): GridColDef {
  if (!config) {
    return column;
  }

  const sortable = config.sortableFields.includes(column.field);
  const operatorNames = config.filters[column.field];

  if (!operatorNames || operatorNames.length === 0) {
    return { ...column, sortable, filterable: false };
  }

  const filterOperators = mapFilterOperators(operatorNames);

  if (filterOperators.length === 0) {
    return { ...column, sortable, filterable: false };
  }

  return {
    ...column,
    sortable,
    filterable: true,
    filterOperators,
  };
}

/**
 * Hook that bridges @csi-foxbyte/react-table with MUI DataGrid.
 *
 * Takes the state from useServerTable and useTableConfig hooks along with
 * column definitions, and returns props ready to spread onto a DataGrid.
 *
 * @param tableState - State from useServerTable hook
 * @param config - Config from useTableConfig hook (optional, enables filter operators)
 * @param columns - Base column definitions
 * @returns Props to spread onto MUI DataGrid
 *
 * @example
 * ```tsx
 * const tableState = useServerTable("users", queryAdapter);
 * const config = useTableConfig("users", configAdapter);
 *
 * const baseColumns: GridColDef[] = [
 *   { field: "id", headerName: "ID", width: 90 },
 *   { field: "name", headerName: "Name", width: 150 },
 *   { field: "age", headerName: "Age", width: 100, type: "number" },
 * ];
 *
 * const gridProps = useMuiServerTable(tableState, config, baseColumns);
 *
 * return <DataGrid {...gridProps} />;
 * ```
 */
export function useMuiServerTable<T extends object>(
  tableState: ServerTableState<T>,
  config: TableConfig | undefined,
  columns: GridColDef[],
): MuiServerTableProps<T> {
  const processedColumns = useMemo(
    () => columns.map((col) => processColumn(col, config)),
    [columns, config],
  );

  const paginationModel: GridPaginationModel = tableState.pagination;

  const onPaginationModelChange = useCallback(
    (model: GridPaginationModel) => {
      tableState.setPagination(model as PaginationModel);
    },
    [tableState],
  );

  const filterModel = useMemo(
    () => toMuiFilterModel(tableState.filter),
    [tableState.filter],
  );

  const onFilterModelChange = useCallback(
    (model: GridFilterModel) => {
      tableState.setFilter(toFilterModel(model));
    },
    [tableState],
  );

  const sortModel = useMemo(
    () => toMuiSortModel(tableState.sort),
    [tableState.sort],
  );

  const onSortModelChange = useCallback(
    (model: GridSortModel) => {
      tableState.setSort(toSortModel(model));
    },
    [tableState],
  );

  return {
    rows: tableState.data,
    rowCount: tableState.totalCount,
    loading: tableState.loading,
    columns: processedColumns,

    pagination: true,
    paginationMode: "server",
    paginationModel,
    onPaginationModelChange,

    filterMode: "server",
    filterModel,
    onFilterModelChange,

    sortingMode: "server",
    sortModel,
    onSortModelChange,
  };
}
