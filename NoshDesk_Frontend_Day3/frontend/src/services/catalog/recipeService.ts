import apiClient from '../../api/apiClient';
import type { Recipe, RecipeFormData } from '../../types/noshdesk';

export const recipeService = {
  getByProduct: (productId: string): Promise<{ data: Recipe | null }> =>
    apiClient.get(`/recipes/by-product/${productId}`),

  upsert: (productId: string, data: RecipeFormData): Promise<{ data: unknown }> =>
    apiClient.put(`/recipes/by-product/${productId}`, data),
};
