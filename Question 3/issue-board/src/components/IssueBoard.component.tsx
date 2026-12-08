import { useState, useEffect } from "react";
import type {
    Issue,
    StatusFilter,
    LoadIssues
} from "../types/issue";
import { useDebounce } from "../hooks/useDebounce";

interface Props {
    loadIssues: LoadIssues;
}

export default function IssueBoard({ loadIssues }: Props) {

    const [query, setQuery] = useState("");
    const debouncedValue = useDebounce(query, 300);
    const debouncedQuery: string | null =
        debouncedValue === query ? debouncedValue : null;
    const [status, setStatus] =
        useState<StatusFilter>("ALL");
    const [issues, setIssues] = useState<Issue[]>([]);
    const [selectedId, setSelectedId] =
        useState<number | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [retry, setRetry] = useState(0);

    useEffect(() => {
        if (debouncedQuery === null) {
            setLoading(true);
            setError(null);
            return;
        }

        const controller = new AbortController();
        let active = true;

        async function fetchIssues() {
            setLoading(true);
            setError(null);

            try {
                const data = await loadIssues({
                    query: debouncedQuery!,
                    status,
                    signal: controller.signal
                });

                if (!active) return;

                setIssues(data);

                setSelectedId(id =>
                    data.some(issue => issue.id === id)
                        ? id
                        : null
                );

            } catch (err) {
                if (!active) return;

                if (err instanceof Error &&
                    err.name === "AbortError") {
                    return;
                }

                setError(
                    err instanceof Error
                        ? err.message
                        : "Failed to load issues"
                );

            } finally {
                if (active) {
                    setLoading(false);
                }
            }
        }

        fetchIssues();

        return () => {
            active = false;
            controller.abort();
        };

    }, [debouncedQuery, status, retry, loadIssues]);

    return (
        <div>
            <h1>Issue Board</h1>

            <label htmlFor="search">Search issues</label>

            <input
                id="search"
                value={query}
                onChange={e => setQuery(e.target.value)}
                placeholder="Search"
            />

            <label htmlFor="status">Status</label>

            <select
                id="status"
                value={status}
                onChange={e =>
                    setStatus(e.target.value as StatusFilter)
                }
            >
                <option value="ALL">All</option>
                <option value="OPEN">Open</option>
                <option value="CLOSED">Closed</option>
                <option value="IN_PROGRESS">
                    In Progress
                </option>
            </select>

            {loading && <p role="status">Loading...</p>}

            {!loading && error && (
                <div role="alert">
                    <p>{error}</p>
                    <button onClick={() => setRetry(r => r + 1)}>
                        Retry
                    </button>
                </div>
            )}

            {!loading && !error && issues.length === 0 && (
                <p>No issues found</p>
            )}

            {!loading && !error && (
                <ul>
                    {issues.map(issue => (
                        <li key={issue.id}>
                            <button
                                aria-pressed={selectedId === issue.id}
                                onClick={() => setSelectedId(issue.id)}
                            >
                                {issue.title} - {issue.status}
                            </button>
                        </li>
                    ))}
                </ul>
            )}
        </div>
    );
}