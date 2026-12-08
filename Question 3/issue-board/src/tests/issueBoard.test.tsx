import {
    render,
    screen,
    fireEvent,
    act,
    cleanup
} from "@testing-library/react";

import {
    vi,
    describe,
    it,
    expect,
    beforeEach,
    afterEach
} from "vitest";

import IssueBoard from "../components/IssueBoard.component";
import type { Issue, LoadIssues } from "../types/issue";

const issues: Issue[] = [
    { id: 1, title: "Pump failure", status: "OPEN" },
    { id: 2, title: "Motor failure", status: "OPEN" },
    { id: 3, title: "Login issue", status: "CLOSED" }
];

beforeEach(() => {
    vi.useFakeTimers();
});

afterEach(() => {
    cleanup();
    vi.useRealTimers();
});

async function wait(ms = 0) {
    await act(async () => {
        await vi.advanceTimersByTimeAsync(ms);
    });
}

describe("IssueBoard", () => {

    it("debounces search by 300ms", async () => {

        const loadIssues = vi.fn<LoadIssues>()
            .mockResolvedValue(issues);

        render(<IssueBoard loadIssues={loadIssues} />);

        await wait();

        expect(loadIssues).toHaveBeenCalledTimes(1);

        const input = screen.getByLabelText("Search issues");

        fireEvent.change(input, {
            target: { value: "P" }
        });

        await wait(100);

        fireEvent.change(input, {
            target: { value: "Pump" }
        });

        await wait(299);

        expect(loadIssues).toHaveBeenCalledTimes(1);

        await wait(1);

        expect(loadIssues).toHaveBeenCalledTimes(2);

        expect(loadIssues).toHaveBeenLastCalledWith(
            expect.objectContaining({
                query: "Pump"
            })
        );
    });


    it("cancels and ignores stale requests", async () => {

        let resolveOld!: (data: Issue[]) => void;

        const oldRequest = new Promise<Issue[]>(resolve => {
            resolveOld = resolve;
        });

        const loadIssues = vi.fn<LoadIssues>()
            .mockReturnValueOnce(oldRequest)
            .mockResolvedValueOnce([issues[1]!]);

        render(<IssueBoard loadIssues={loadIssues} />);

        const signal = loadIssues.mock.calls[0]![0].signal;

        fireEvent.change(
            screen.getByLabelText("Search issues"),
            { target: { value: "Motor" } }
        );

        expect(signal.aborted).toBe(true);

        await wait(300);

        await act(async () => {
            resolveOld([issues[0]!]);
        });

        expect(
            screen.queryByText("Motor failure - OPEN")
        ).not.toBeNull();

        expect(
            screen.queryByText("Pump failure - OPEN")
        ).toBeNull();
    });


    it("displays error and retries failed requests", async () => {

        const loadIssues = vi.fn<LoadIssues>()
            .mockRejectedValueOnce(new Error("Server error"))
            .mockResolvedValueOnce([]);

        render(<IssueBoard loadIssues={loadIssues} />);

        expect(
            screen.queryByText("Loading...")
        ).not.toBeNull();

        await wait();

        expect(
            screen.queryByText("Server error")
        ).not.toBeNull();

        fireEvent.click(screen.getByText("Retry"));

        await wait();

        expect(loadIssues).toHaveBeenCalledTimes(2);

        expect(
            screen.queryByText("Server error")
        ).toBeNull();

        expect(
            screen.queryByText("No issues found")
        ).not.toBeNull();
    });


    it("preserves selection when issue remains in results", async () => {

        const loadIssues = vi.fn<LoadIssues>()
            .mockResolvedValueOnce(issues)
            .mockResolvedValueOnce([issues[0]!])
            .mockResolvedValueOnce([issues[2]!])
            .mockResolvedValueOnce(issues);

        render(<IssueBoard loadIssues={loadIssues} />);

        await wait();

        fireEvent.click(
            screen.getByText("Pump failure - OPEN")
        );

        expect(
            screen.getByText("Pump failure - OPEN")
                .getAttribute("aria-pressed")
        ).toBe("true");

        fireEvent.change(
            screen.getByLabelText("Status"),
            { target: { value: "OPEN" } }
        );

        await wait();

        expect(
            screen.getByText("Pump failure - OPEN")
                .getAttribute("aria-pressed")
        ).toBe("true");

        fireEvent.change(
            screen.getByLabelText("Status"),
            { target: { value: "CLOSED" } }
        );

        await wait();

        expect(
            screen.queryByText("Pump failure - OPEN")
        ).toBeNull();

        fireEvent.change(
            screen.getByLabelText("Status"),
            { target: { value: "ALL" } }
        );

        await wait();

        expect(
            screen.getByText("Pump failure - OPEN")
                .getAttribute("aria-pressed")
        ).toBe("false");
    });


    it("cancels pending request on unmount", () => {

        const loadIssues = vi.fn<LoadIssues>()
            .mockReturnValue(
                new Promise<Issue[]>(() => {})
            );

        const { unmount } = render(
            <IssueBoard loadIssues={loadIssues} />
        );

        const signal = loadIssues.mock.calls[0]![0].signal;

        unmount();

        expect(signal.aborted).toBe(true);
    });

});