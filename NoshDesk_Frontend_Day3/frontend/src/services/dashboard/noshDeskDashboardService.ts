import apiClient from '../../api/apiClient';
import type { NoshDeskDashboard } from '../../types/noshdeskDay3';

export const noshDeskDashboardService = {
  get: (): Promise<{ data: NoshDeskDashboard }> =>
    apiClient.get('/noshdesk-dashboard'),
};
