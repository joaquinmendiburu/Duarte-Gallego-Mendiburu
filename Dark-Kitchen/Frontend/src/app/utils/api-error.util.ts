const API_ERROR_CODE_PREFIX = /^[A-Z][A-Z0-9_]*:\s*/;

export function getApiErrorMessage(error: unknown): string {
  const message = error instanceof Error ? error.message : String(error ?? '');
  return message.replace(API_ERROR_CODE_PREFIX, '');
}
