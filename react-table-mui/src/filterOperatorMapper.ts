import {
  GridFilterOperator,
  getGridStringOperators,
  getGridNumericOperators,
  getGridBooleanOperators,
  getGridDateOperators,
  getGridSingleSelectOperators,
} from "@mui/x-data-grid";

function getAllOperators(): GridFilterOperator[] {
  return [
    ...getGridStringOperators(),
    ...getGridNumericOperators(),
    ...getGridBooleanOperators(),
    ...getGridDateOperators(),
    ...getGridSingleSelectOperators(),
  ];
}

/**
 * Maps operator names (strings) from the backend to MUI GridFilterOperator objects.
 *
 * Searches across all MUI operator types to find matches, regardless of column type.
 * The backend determines which operators are valid for a field.
 *
 * @param operatorNames - Array of operator name strings from backend
 * @returns Array of GridFilterOperator objects matching the operator names
 *
 * @example
 * ```ts
 * const operators = mapFilterOperators(['contains', 'equals', 'startsWith']);
 * const numericOps = mapFilterOperators(['=', '!=', '>', '<']);
 * ```
 */
export function mapFilterOperators(
  operatorNames: string[],
): GridFilterOperator[] {
  const allOperators = getAllOperators();
  return allOperators.filter((op) => operatorNames.includes(op.value));
}
