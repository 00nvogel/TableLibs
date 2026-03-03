import { useQuery } from "@tanstack/react-query";
import { TableConfig, TableConfigAdapter } from "./types";

/**
 * Hook to fetch table configuration from the server.
 *
 * Retrieves the available filter operators for each field, sortable fields,
 * quick filter availability, and default sort configuration.
 *
 * @param name - Unique identifier for the table (used as query key)
 * @param adapter - Async function that fetches the config from the server
 * @returns Table configuration or undefined while loading
 *
 * @example
 * ```tsx
 * const config = useTableConfig("users", async () => {
 *   const response = await fetch("/api/users/config");
 *   return response.json();
 * });
 *
 * if (config) {
 *   console.log(config.filters); // { name: ["contains", "equals"], age: ["=", ">", "<"] }
 *   console.log(config.sortableFields); // ["name", "age", "createdAt"]
 *   console.log(config.quickFilterAvailable); // true
 *   console.log(config.defaultSort); // { field: "createdAt", direction: "desc" }
 * }
 * ```
 */
export function useTableConfig(
  name: string,
  adapter: TableConfigAdapter
): TableConfig | undefined {
  const { data } = useQuery({
    queryKey: ["table-config", name],
    queryFn: adapter,
    staleTime: Infinity,
    gcTime: Infinity,
  });

  return data;
}
