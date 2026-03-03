/**
 * A single filter item for filtering data
 */
export type FilterItem = {
  field: string;
  value: unknown;
  operator: string;
};

/**
 * Filter model containing multiple filter items
 */
export type FilterModel = {
  items: FilterItem[];
  logicOperator?: "and" | "or";
  quickFilterValue?: string;
};

/**
 * Pagination model for page-based navigation
 */
export type PaginationModel = {
  page: number;
  pageSize: number;
};

/**
 * Sort model for single-field sorting
 */
export type SortModel = {
  field: string;
  direction: "asc" | "desc";
};

/**
 * Request payload sent to the table query endpoint
 */
export type TableRequest = {
  filter?: FilterModel;
  pagination: PaginationModel;
  sort?: SortModel;
};

/**
 * Result returned from a table query
 */
export type TableResult<T> = {
  data: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
};

/**
 * Default sort configuration
 */
export type DefaultSort = {
  field: string;
  direction: "asc" | "desc";
};

/**
 * Table configuration returned from the config endpoint
 */
export type TableConfig = {
  filters: Record<string, string[]>;
  quickFilterAvailable: boolean;
  sortableFields: string[];
  defaultSort?: DefaultSort;
};

/**
 * Adapter function for querying table data from the server.
 * Can return null/undefined if no data is available.
 */
export type TableQueryAdapter<T> = (
  request: TableRequest
) => Promise<TableResult<T> | null | undefined>;

/**
 * Adapter function for fetching table configuration
 */
export type TableConfigAdapter = () => Promise<TableConfig>;
