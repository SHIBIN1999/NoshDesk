import apiClient from '../../api/apiClient';
import type { NoshDeskSaleFormData, NoshDeskSaleResult } from '../../types/noshdeskDay3';

export const noshDeskSaleService = {
  complete: (data: NoshDeskSaleFormData): Promise<{ data: NoshDeskSaleResult }> =>
    apiClient.post('/nosh-desk-sales/complete', data),
};
