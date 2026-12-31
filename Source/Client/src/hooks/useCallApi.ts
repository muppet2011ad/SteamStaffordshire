import { ZodType } from "zod"

const useCallApi = async (path: string, method: "GET", options: {responseType?: ZodType} = {}) => {
    let baseUrl = "";

    if (import.meta.env.DEV) {
        baseUrl = "http://localhost:5019/"
    }

    const response = await fetch(path, {method});

    if (response.status >= 400) {
        throw new ApiCallError(await response.text(), response.status);
    }

    if (!options.responseType) {
        return await response.text();
    }

    return await options.responseType.parseAsync(await response.json());
}

class ApiCallError extends Error {
    message: string;
    status: number;
    cause: any;

    constructor(
        message: string,
        status: number,
        cause?: any
    ) {
        super();
        this.message = message;
        this.status = status;
        this.cause = cause;
    }
}

export { useCallApi, ApiCallError }