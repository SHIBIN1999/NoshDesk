import apiClient from '../../api/apiClient';
import type { RawMaterial, RawMaterialFormData, RawMaterialWasteFormData, RawMaterialWasteResult } from '../../types/noshdesk';

const BASE = '/rawmaterials';

export const rawMaterialService = {
  getAll: (isActive = true): Promise<{ data: RawMaterial[] }> =>
    apiClient.get(BASE, { params: { isActive } }),

  create: (data: RawMaterialFormData): Promise<{ data: RawMaterial }> =>
    apiClient.post(BASE, data),

  update: (id: string, data: RawMaterialFormData): Promise<void> =>
    apiClient.put(`${BASE}/${id}`, data),

  // NoshDesk Day 2
  waste: (id: string, data: RawMaterialWasteFormData): Promise<{ data: RawMaterialWasteResult }> =>
    apiClient.post(`${BASE}/${id}/waste`, data),
};
