import { useCallback, useEffect, useState } from 'react'

interface AsyncState<T> {
  data: T | null
  loading: boolean
  error: string | null
}

export interface AsyncData<T> extends AsyncState<T> {
  reload: () => void
}

// Server-state hook: aborts stale requests on dependency change and keeps the
// previous data visible while a refresh is in flight.
export function useAsyncData<T>(fetcher: (signal: AbortSignal) => Promise<T>): AsyncData<T> {
  const [state, setState] = useState<AsyncState<T>>({ data: null, loading: true, error: null })
  const [reloadToken, setReloadToken] = useState(0)

  useEffect(() => {
    const controller = new AbortController()
    setState(prev => ({ ...prev, loading: true, error: null }))
    fetcher(controller.signal)
      .then(data => setState({ data, loading: false, error: null }))
      .catch((error: unknown) => {
        if (controller.signal.aborted) return
        const message = error instanceof Error ? error.message : 'Something went wrong.'
        setState(prev => ({ ...prev, loading: false, error: message }))
      })
    return () => controller.abort()
  }, [fetcher, reloadToken])

  const reload = useCallback(() => setReloadToken(token => token + 1), [])

  return { ...state, reload }
}
