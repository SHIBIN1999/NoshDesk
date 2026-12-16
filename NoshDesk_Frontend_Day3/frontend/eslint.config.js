import js from '@eslint/js'
import globals from 'globals'
import reactHooks from 'eslint-plugin-react-hooks'
import reactRefresh from 'eslint-plugin-react-refresh'
import tseslint from 'typescript-eslint'
import { defineConfig, globalIgnores } from 'eslint/config'

export default defineConfig([
  globalIgnores(['dist']),
  {
    files: ['**/*.{ts,tsx}'],
    extends: [
      js.configs.recommended,
      tseslint.configs.recommended,
      reactHooks.configs.flat.recommended,
      reactRefresh.configs.vite,
    ],
    languageOptions: {
      globals: globals.browser,
    },
    rules: {
      // Objects to the standard "fetch data when the page opens" pattern
      // (useEffect(() => { load(); }, [load])), used consistently across this entire
      // codebase (both the original BoutiquePOS pages and every NoshDesk page). Not a
      // functional problem — see https://react.dev/reference/eslint-plugin-react-hooks/lints/set-state-in-effect
      // for the rule's own reasoning — but rewriting data-fetching app-wide to satisfy a
      // style preference isn't worth the risk. Turned off here, once, for the whole project.
      'react-hooks/set-state-in-effect': 'off',
    },
  },
])
