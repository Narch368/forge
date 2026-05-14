namespace Forge.Results;

/// <summary>
/// Provides functional combinators — <c>Map</c>, <c>Bind</c>, <c>Tap</c>, <c>Match</c>,
/// and <c>MapError</c> — over <see cref="Result"/> and <see cref="Result{T}"/>, including async
/// overloads for <see cref="Task{TResult}"/>-wrapped inputs.
/// </summary>
/// <remarks>
/// These extensions let you compose a pipeline of result-returning operations without nested
/// <see langword="if"/> statements. Each combinator short-circuits on failure — once a
/// <see cref="Result{T}"/> carries an <see cref="Error"/>, the subsequent <c>Map</c> or
/// <c>Bind</c> calls return that same error unchanged.
/// </remarks>
public static class ResultExtensions
{
    /// <summary>
    /// Projects the value of a successful <see cref="Result{TIn}"/> into a new shape.
    /// </summary>
    /// <typeparam name="TIn">The input value type.</typeparam>
    /// <typeparam name="TOut">The output value type.</typeparam>
    /// <param name="result">The result to map.</param>
    /// <param name="mapper">The function that transforms the input value into the output value. Invoked only when <paramref name="result"/> is successful.</param>
    /// <returns>
    /// A new <see cref="Result{TOut}"/> containing the mapped value when the input is successful,
    /// or the original <see cref="Error"/> propagated unchanged when the input has failed.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="mapper"/> is <see langword="null"/>.</exception>
    public static Result<TOut> Map<TIn, TOut>(this Result<TIn> result, Func<TIn, TOut> mapper)
    {
        ArgumentNullException.ThrowIfNull(mapper);

        // IsSuccess guarantees Value was supplied to Success(T) and is non-default.
        return result.IsSuccess
            ? Result<TOut>.Success(mapper(result.Value!))
            : Result<TOut>.Failure(result.Error);
    }

    /// <summary>
    /// Chains the value of a successful <see cref="Result{TIn}"/> into another result-returning
    /// operation. Short-circuits on failure.
    /// </summary>
    /// <typeparam name="TIn">The input value type.</typeparam>
    /// <typeparam name="TOut">The output value type.</typeparam>
    /// <param name="result">The result to bind.</param>
    /// <param name="binder">The function that produces the next <see cref="Result{TOut}"/>. Invoked only when <paramref name="result"/> is successful.</param>
    /// <returns>
    /// The <see cref="Result{TOut}"/> produced by <paramref name="binder"/> when the input is
    /// successful, or the original <see cref="Error"/> propagated unchanged when the input has
    /// failed.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="binder"/> is <see langword="null"/>.</exception>
    public static Result<TOut> Bind<TIn, TOut>(this Result<TIn> result, Func<TIn, Result<TOut>> binder)
    {
        ArgumentNullException.ThrowIfNull(binder);

        // IsSuccess guarantees Value was supplied to Success(T) and is non-default.
        return result.IsSuccess
            ? binder(result.Value!)
            : Result<TOut>.Failure(result.Error);
    }

    /// <summary>
    /// Executes a side-effecting action on the value of a successful <see cref="Result{T}"/> and
    /// returns the original result unchanged.
    /// </summary>
    /// <typeparam name="T">The result's value type.</typeparam>
    /// <param name="result">The result to tap.</param>
    /// <param name="action">The action to execute. Invoked only when <paramref name="result"/> is successful.</param>
    /// <returns>The original <paramref name="result"/>, unmodified.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="action"/> is <see langword="null"/>.</exception>
    /// <remarks>
    /// Useful for logging or other observability side effects that should not alter the pipeline.
    /// </remarks>
    public static Result<T> Tap<T>(this Result<T> result, Action<T> action)
    {
        ArgumentNullException.ThrowIfNull(action);

        if (result.IsSuccess)
        {
            // IsSuccess guarantees Value was supplied to Success(T) and is non-default.
            action(result.Value!);
        }

        return result;
    }

    /// <summary>
    /// Reduces a <see cref="Result{TIn}"/> to a single value by invoking one of two callbacks
    /// depending on success or failure.
    /// </summary>
    /// <typeparam name="TIn">The result's value type.</typeparam>
    /// <typeparam name="TOut">The unified return type.</typeparam>
    /// <param name="result">The result to match against.</param>
    /// <param name="onSuccess">Invoked with the success value when <paramref name="result"/> is successful.</param>
    /// <param name="onFailure">Invoked with the <see cref="Error"/> when <paramref name="result"/> has failed.</param>
    /// <returns>The value returned by whichever callback was invoked.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="onSuccess"/> or <paramref name="onFailure"/> is <see langword="null"/>.</exception>
    public static TOut Match<TIn, TOut>(this Result<TIn> result, Func<TIn, TOut> onSuccess, Func<Error, TOut> onFailure)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);

        // IsSuccess guarantees Value was supplied to Success(T) and is non-default.
        return result.IsSuccess
            ? onSuccess(result.Value!)
            : onFailure(result.Error);
    }

    /// <summary>
    /// Transforms the <see cref="Error"/> of a failed <see cref="Result{T}"/>. A successful
    /// result is returned unchanged.
    /// </summary>
    /// <typeparam name="T">The result's value type.</typeparam>
    /// <param name="result">The result whose error should be re-mapped.</param>
    /// <param name="mapper">The function that maps the original <see cref="Error"/> to a new one.</param>
    /// <returns>
    /// The original successful result, or a new failed <see cref="Result{T}"/> carrying the
    /// re-mapped error.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="mapper"/> is <see langword="null"/>.</exception>
    public static Result<T> MapError<T>(this Result<T> result, Func<Error, Error> mapper)
    {
        ArgumentNullException.ThrowIfNull(mapper);

        return result.IsSuccess
            ? result
            : Result<T>.Failure(mapper(result.Error));
    }

    /// <summary>
    /// Reduces a <see cref="Result"/> to a single value by invoking one of two callbacks
    /// depending on success or failure.
    /// </summary>
    /// <typeparam name="TOut">The unified return type.</typeparam>
    /// <param name="result">The result to match against.</param>
    /// <param name="onSuccess">Invoked when <paramref name="result"/> is successful.</param>
    /// <param name="onFailure">Invoked with the <see cref="Error"/> when <paramref name="result"/> has failed.</param>
    /// <returns>The value returned by whichever callback was invoked.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="onSuccess"/> or <paramref name="onFailure"/> is <see langword="null"/>.</exception>
    public static TOut Match<TOut>(this Result result, Func<TOut> onSuccess, Func<Error, TOut> onFailure)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);

        return result.IsSuccess ? onSuccess() : onFailure(result.Error);
    }

    /// <summary>
    /// Asynchronously projects the value of a successful <see cref="Result{TIn}"/> into a new shape.
    /// </summary>
    /// <typeparam name="TIn">The input value type.</typeparam>
    /// <typeparam name="TOut">The output value type.</typeparam>
    /// <param name="result">The result to map.</param>
    /// <param name="mapper">The asynchronous function that transforms the input value. Invoked only when <paramref name="result"/> is successful.</param>
    /// <returns>
    /// A task producing the mapped <see cref="Result{TOut}"/>, or the original <see cref="Error"/>
    /// propagated unchanged when the input has failed.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="mapper"/> is <see langword="null"/>.</exception>
    public static async Task<Result<TOut>> MapAsync<TIn, TOut>(this Result<TIn> result, Func<TIn, Task<TOut>> mapper)
    {
        ArgumentNullException.ThrowIfNull(mapper);

        if (!result.IsSuccess)
        {
            return Result<TOut>.Failure(result.Error);
        }

        // IsSuccess guarantees Value was supplied to Success(T) and is non-default.
        TOut mapped = await mapper(result.Value!).ConfigureAwait(false);
        return Result<TOut>.Success(mapped);
    }

    /// <summary>
    /// Asynchronously chains the value of a successful <see cref="Result{TIn}"/> into another
    /// result-returning operation. Short-circuits on failure.
    /// </summary>
    /// <typeparam name="TIn">The input value type.</typeparam>
    /// <typeparam name="TOut">The output value type.</typeparam>
    /// <param name="result">The result to bind.</param>
    /// <param name="binder">The asynchronous function that produces the next <see cref="Result{TOut}"/>. Invoked only when <paramref name="result"/> is successful.</param>
    /// <returns>
    /// A task producing the <see cref="Result{TOut}"/> from <paramref name="binder"/>, or the
    /// original <see cref="Error"/> propagated unchanged when the input has failed.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="binder"/> is <see langword="null"/>.</exception>
    public static async Task<Result<TOut>> BindAsync<TIn, TOut>(this Result<TIn> result, Func<TIn, Task<Result<TOut>>> binder)
    {
        ArgumentNullException.ThrowIfNull(binder);

        if (!result.IsSuccess)
        {
            return Result<TOut>.Failure(result.Error);
        }

        // IsSuccess guarantees Value was supplied to Success(T) and is non-default.
        return await binder(result.Value!).ConfigureAwait(false);
    }

    /// <summary>
    /// Projects the value of a successful <see cref="Result{TIn}"/> produced by an async operation
    /// into a new shape using a synchronous mapper.
    /// </summary>
    /// <typeparam name="TIn">The input value type.</typeparam>
    /// <typeparam name="TOut">The output value type.</typeparam>
    /// <param name="resultTask">The task producing the result to map.</param>
    /// <param name="mapper">The function that transforms the input value. Invoked only when the awaited result is successful.</param>
    /// <returns>A task producing the mapped <see cref="Result{TOut}"/>, or the propagated error.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="resultTask"/> or <paramref name="mapper"/> is <see langword="null"/>.</exception>
    public static async Task<Result<TOut>> Map<TIn, TOut>(this Task<Result<TIn>> resultTask, Func<TIn, TOut> mapper)
    {
        ArgumentNullException.ThrowIfNull(resultTask);
        ArgumentNullException.ThrowIfNull(mapper);

        Result<TIn> result = await resultTask.ConfigureAwait(false);
        return result.Map(mapper);
    }

    /// <summary>
    /// Chains the value of a successful <see cref="Result{TIn}"/> produced by an async operation
    /// into another result-returning operation using a synchronous binder.
    /// </summary>
    /// <typeparam name="TIn">The input value type.</typeparam>
    /// <typeparam name="TOut">The output value type.</typeparam>
    /// <param name="resultTask">The task producing the result to bind.</param>
    /// <param name="binder">The function that produces the next <see cref="Result{TOut}"/>. Invoked only when the awaited result is successful.</param>
    /// <returns>A task producing the chained <see cref="Result{TOut}"/>, or the propagated error.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="resultTask"/> or <paramref name="binder"/> is <see langword="null"/>.</exception>
    public static async Task<Result<TOut>> Bind<TIn, TOut>(this Task<Result<TIn>> resultTask, Func<TIn, Result<TOut>> binder)
    {
        ArgumentNullException.ThrowIfNull(resultTask);
        ArgumentNullException.ThrowIfNull(binder);

        Result<TIn> result = await resultTask.ConfigureAwait(false);
        return result.Bind(binder);
    }
}
