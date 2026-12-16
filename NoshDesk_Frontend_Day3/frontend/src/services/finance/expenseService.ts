import apiClient from '../../api/apiClient';
import type { Expense, ExpenseFormData } from '../../types/noshdeskDay3';

const BASE = '/expenses';

export const expenseService = {
  getAll: (params?: { terminalId?: string; fromDate?: string; toDate?: string }): Promise<{ data: Expense[] }> =>
    apiClient.get(BASE, { params }),

  create: (data: ExpenseFormData): Promise<{ data: Expense }> =>
    apiClient.post(BASE, data),
};
