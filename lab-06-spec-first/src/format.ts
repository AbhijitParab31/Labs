// About this file: shows an amount with thousands separators, for example 5,700.
export const formatAmount = (amount: number): string => amount.toLocaleString('en-US');
