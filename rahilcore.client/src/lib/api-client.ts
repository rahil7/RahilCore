
import type { ApiResponse } from "../types/api";

export class ApiError extends Error {
    public readonly status: number;

    constructor(message: string, status: number) {
        super(message);

        this.name = "ApiError";
        this.status = status;
    }
}

async function readError(response: Response): Promise<string> {
    const body = await response.json().catch(() => null) as {
        message?: string;
        Message?: string;
        data?: string[];
    } | null;

    if (body?.data?.length) {
        return body.data.join("\n");
    }

    return body?.message
        ?? body?.Message
        ?? `Request gagal (${response.status}).`;
}

async function request<T>(
    url: string,
    options: RequestInit = {},
    responseType: "json" | "blob" = "json",
): Promise<T> {
    const isFormData = options.body instanceof FormData;

    const response = await fetch(url, {
        ...options,
        credentials: "include",
        headers: {
            ...(options.body != null && !isFormData
                ? { "Content-Type": "application/json" }
                : {}),
            ...options.headers,
        },
    });

    if (!response.ok) {
        throw new ApiError(
            await readError(response),
            response.status
        );
    }

    if (response.status === 204) {
        return undefined as T;
    }

    if (responseType === "blob") {
        return await response.blob() as T;
    }

    return response.json() as Promise<T>;
}

export const apiClient = {
    get<T>(url: string): Promise<T> {
        return request<T>(url, {
            method: "GET",
        });
    },

    getBlob(url: string): Promise<Blob> {
        return request<Blob>(
            url,
            { method: "GET" },
            "blob"
        );
    },

    post<T>(url: string, data?: unknown): Promise<T> {
        return request<T>(url, {
            method: "POST",
            ...(data !== undefined
                ? {
                    body: data instanceof FormData
                        ? data
                        : JSON.stringify(data),
                }
                : {}),
        });
    },

    patch<T>(url: string, data?: unknown): Promise<T> {
        return request<T>(url, {
            method: "PATCH",
            ...(data !== undefined && {
                body: data instanceof FormData
                    ? data
                    : JSON.stringify(data),
            }),
        });
    },

    put<T>(url: string, data?: unknown): Promise<T> {
        return request<T>(url, {
            method: "PUT",
            ...(data !== undefined && {
                body: data instanceof FormData
                    ? data
                    : JSON.stringify(data),
            }),
        });
    },

    delete<T>(url: string, data?: unknown): Promise<T> {
        return request<T>(url, {
            method: "DELETE",
            ...(data !== undefined
                ? {
                    body: JSON.stringify(data),
                }
                : {}),
        });
    },
};

export type { ApiResponse };
