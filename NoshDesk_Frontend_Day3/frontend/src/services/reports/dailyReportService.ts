import apiClient from '../../api/apiClient';
import type { DailyReport } from '../../types/noshdeskDay3';

export const dailyReportService = {
  get: (date: string, terminalId?: string): Promise<{ data: DailyReport }> =>
    apiClient.get('/daily-report', { params: { date, terminalId } }),
};
