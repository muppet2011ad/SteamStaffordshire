import { ZodType } from "zod"

const useCallApi = async <ResponseType extends ZodType>
    (method: "GET", path: string, options: {responseType: ResponseType}) => 
{
    let baseUrl = "";

    if (import.meta.env.DEV) {
        baseUrl = "api"
    }

    const response = await fetch(`${baseUrl}/${path}`, {method});

    if (response.status >= 400) {
        throw new ApiCallError(await response.text(), response.status);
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