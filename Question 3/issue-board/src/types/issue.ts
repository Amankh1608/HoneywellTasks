export type IssueStatus = "OPEN" | "CLOSED" | "IN_PROGRESS";

export type StatusFilter = IssueStatus | "ALL";

export interface Issue {
    id: number;
    title: string;
    status: IssueStatus;
}

export interface LoadIssuesParams {
    query: string;
    status: StatusFilter;
    signal: AbortSignal;
}

export type LoadIssues = (
    params: LoadIssuesParams
) => Promise<Issue[]>;