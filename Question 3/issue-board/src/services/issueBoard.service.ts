import type { LoadIssues } from "../types/issue";

export const loadIssues: LoadIssues = async ({
    query,
    status,
    signal
}) => {

    const params = new URLSearchParams({
        query,
        status
    });

    const response = await fetch(
        `/api/issues?${params.toString()}`,
        { signal }
    );

    if (!response.ok) {
        throw new Error("Failed to load issues");
    }

    return response.json();
};