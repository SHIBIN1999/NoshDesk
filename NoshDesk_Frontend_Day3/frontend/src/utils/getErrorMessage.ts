// Shared error-message helper — extracted from six near-identical private copies across
// NoshDesk pages (ProductsPage, ProductRecipePage, ExpensesPage, CreditPage,
// TerminalSessionsPage, NoshDeskPOSPage) to fix @typescript-eslint/no-explicit-any project-wide
// without duplicating the same function into every file that needs it.
//
// Narrows an unknown catch-block error down to the API's { error: string } shape.
// Axios rejects with an object shaped roughly like { response: { data: { error?: string } } },
// but that isn't guaranteed at the type level, so every layer is checked before being trusted.
export function getErrorMessage(err: unknown, fallback: string): string {
  if (
    typeof err === 'object' && err !== null && 'response' in err &&
    typeof (err as { response?: unknown }).response === 'object'
  ) {
    const response = (err as { response?: { data?: { error?: unknown } } }).response;
    const message = response?.data?.error;
    if (typeof message === 'string' && message.length > 0) return message;
  }
  return fallback;
}
