import { useQuery } from "@tanstack/react-query";
import { useCallback, useState } from "react";
import {
  FilterModel,
  PaginationModel,
  SortModel,
  TableQueryAdapter,
} from "./types";

/**
 * State returned by useServerTable hook
 */
export type ServerTableState<T> = {
  /** Query result data */
  data: T[];
  /** Total count of rows across all pages */
  totalCount: number;
  /** Total number of pages */
  totalPages: number;
  /** Whether data is currently being fetched */
  loading: boolean;
  /** Current pagination state */
  pagination: PaginationModel;
  /** Update pagination */
  setPagination: (pagination: PaginationModel) => void;
  /** Current filter state */
  filter: FilterModel;
  /** Update filter (resets to page 0) */
  setFilter: (filter: FilterModel) => void;
  /** Current sort state */
  sort: SortModel | undefined;
  /** Update sort */
  setSort: (sort: SortModel | undefined) => void;
};

/**
 * Options for useServerTable hook
 */
export type UseServerTableOptions = {
  /** Initial pagination state */
  initialPagination?: PaginationModel;
  /** Initial filter state */
  initialFilter?: FilterModel;
  /** Initial sort state */
  initialSort?: SortModel;
};

const defaultPagination: PaginationModel = { page: 0, pageSize: 100 };
const defaultFilter: FilterModel = { items: [] };

/**
 * Hook for managing server-side table state with filtering, sorting, and pagination.
 *
 * @param name - Unique identifier for the table (used as query key)
 * @param adapter - Function that fetches data from the server
 * @param options - Optional initial state configuration
 * @returns Table state and setters
 *
 * @example
 * ```tsx
 * const table = useServerTable("users", async (request) => {
 *   const response = await fetch("/api/users/query", {
 *     method: "POST",
 *     body: JSON.stringify(request),
 *   });
 *   return response.json();
 * });
 *
 * // Access state
 * console.log(table.data, table.totalCount, table.loading);
 *
 * // Update pagination
 * table.setPagination({ page: 1, pageSize: 50 });
 *
 * // Update filter
 * table.setFilter({
 *   items: [{ field: "name", operator: "contains", value: "john" }],
 * });
 * ```
 */
export function useServerTable<T>(
  name: string,
  adapter: TableQueryAdapter<T>,
  options?: UseServerTableOptions,
): ServerTableState<T> {
  const [pagination, setPaginationState] = useState<PaginationModel>(
    options?.initialPagination ?? defaultPagination,
  );
  const [filter, setFilterState] = useState<FilterModel>(
    options?.initialFilter ?? defaultFilter,
  );
  const [sort, setSortState] = useState<SortModel | undefined>(
    options?.initialSort,
  );

  const setPagination = useCallback(
    (model: PaginationModel) => setPaginationState(model),
    [],
  );

  const setFilter = useCallback((model: FilterModel) => {
    setFilterState(model);
    setPaginationState((prev) => ({ ...prev, page: 0 }));
  }, []);

  const setSort = useCallback((model: SortModel | undefined) => {
    setSortState(model);
  }, []);

  const query = useQuery({
    queryKey: [name, pagination, filter, sort],
    queryFn: async () =>
      adapter({
        filter:
          filter.items.length > 0 || filter.quickFilterValue
            ? filter
            : undefined,
        pagination,
        sort,
      }),
  });

  return {
    data: query.data?.data ?? [],
    totalCount: query.data?.totalCount ?? 0,
    totalPages: query.data?.totalPages ?? 0,
    loading: query.isFetching,
    pagination,
    setPagination,
    filter,
    setFilter,
    sort,
    setSort,
  };
}
