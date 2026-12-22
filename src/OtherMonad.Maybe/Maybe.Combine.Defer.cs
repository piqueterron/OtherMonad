namespace OtherMonad;

using System.Runtime.CompilerServices;

/// <summary>
/// Extension methods to Maybe Monad
/// </summary>
public static partial class Maybe
{
    /// <summary>
    /// <para>Combine two <see cref="Maybe{TResult}"/> apply <see cref="Func{TSource, TResult}"/> to create new 
    /// <see cref="Maybe{TResult}"><![CDATA[ Maybe<]]><typeparamref name="TResult"/><![CDATA[> ]]></see></para>
    /// </summary>
    /// <typeparam name="TSource">The type of the element of source</typeparam>
    /// <typeparam name="TCombine">The type of the element of combine</typeparam>
    /// <typeparam name="TResult">The type of the value returned by selector</typeparam>
    /// <param name="source">A left value to invoke a combine</param>
    /// <param name="other">A right value to invoke a combine</param>
    /// <param name="select">A combine function to apply to source element with other</param>
    /// <returns><see cref="Maybe{TResult}"><![CDATA[ Deferred<Maybe<]]><typeparamref name="TResult"/><![CDATA[>> ]]></see> or default value</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> or <paramref name="select"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Deferred<Maybe<TResult>> CombineDefer<TSource, TCombine, TResult>(this Deferred<Maybe<TSource>> source, Maybe<TCombine> other, Func<TSource, TCombine, TResult> select)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(select);

        return () => CombineCore(source, other, select);
    }

    /// <summary>
    /// <para>Combine two <see cref="Maybe{TResult}"/> apply <see cref="Func{TSource, TResult}"/> to create new 
    /// <see cref="Maybe{TResult}"><![CDATA[ Maybe<]]><typeparamref name="TResult"/><![CDATA[> ]]></see></para>
    /// </summary>
    /// <typeparam name="TSource">The type of the element of source</typeparam>
    /// <typeparam name="TCombine">The type of the element of combine</typeparam>
    /// <typeparam name="TResult">The type of the value returned by selector</typeparam>
    /// <param name="source">A left value to invoke a combine</param>
    /// <param name="other">A right value to invoke a combine</param>
    /// <param name="select">A combine function to apply to source element with other</param>
    /// <returns><see cref="Maybe{TResult}"><![CDATA[ Deferred<Maybe<]]><typeparamref name="TResult"/><![CDATA[>> ]]></see> or default value</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/>, <paramref name="other"/> or <paramref name="select"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Deferred<Maybe<TResult>> CombineDefer<TSource, TCombine, TResult>(this Deferred<Maybe<TSource>> source, Deferred<Maybe<TCombine>> other, Func<TSource, TCombine, TResult> select)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(other);
        ArgumentNullException.ThrowIfNull(select);

        return () => CombineCore(source, other, select);
    }

    /// <summary>
    /// <para>Combine two <see cref="Maybe{TResult}"/> apply <see cref="Func{TSource, TResult}"/> to create new 
    /// <see cref="Maybe{TResult}"><![CDATA[ Maybe<]]><typeparamref name="TResult"/><![CDATA[> ]]></see></para>
    /// </summary>
    /// <typeparam name="TSource">The type of the element of source</typeparam>
    /// <typeparam name="TCombine">The type of the element of combine</typeparam>
    /// <typeparam name="TResult">The type of the value returned by selector</typeparam>
    /// <param name="source">A left value to invoke a combine</param>
    /// <param name="other">A right value to invoke a combine</param>
    /// <param name="select">A combine function to apply to source element with other</param>
    /// <param name="cancellation">A CancellationToken enables cooperative cancellation between threads, thread pool work items, or Task objects</param>
    /// <returns><see cref="Maybe{TResult}"><![CDATA[ Deferred<Maybe<]]><typeparamref name="TResult"/><![CDATA[>> ]]></see> or default value</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> or <paramref name="select"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DeferredTask<Maybe<TResult>> CombineDefer<TSource, TCombine, TResult>(this DeferredTask<Maybe<TSource>> source, Maybe<TCombine> other, Func<TSource, TCombine, CancellationToken, Task<TResult>> select, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(select);

        return () => CombineCore(source, other, select, cancellation);
    }

    /// <summary>
    /// <para>Combine two <see cref="Maybe{TResult}"/> apply <see cref="Func{TSource, TResult}"/> to create new 
    /// <see cref="Maybe{TResult}"><![CDATA[ Maybe<]]><typeparamref name="TResult"/><![CDATA[> ]]></see></para>
    /// </summary>
    /// <typeparam name="TSource">The type of the element of source</typeparam>
    /// <typeparam name="TCombine">The type of the element of combine</typeparam>
    /// <typeparam name="TResult">The type of the value returned by selector</typeparam>
    /// <param name="source">A left value to invoke a combine</param>
    /// <param name="other">A right value to invoke a combine</param>
    /// <param name="select">A combine function to apply to source element with other</param>
    /// <param name="cancellation">A CancellationToken enables cooperative cancellation between threads, thread pool work items, or Task objects</param>
    /// <returns><see cref="Maybe{TResult}"><![CDATA[ Deferred<Maybe<]]><typeparamref name="TResult"/><![CDATA[>> ]]></see> or default value</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/>, <paramref name="other"/> or <paramref name="select"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DeferredTask<Maybe<TResult>> CombineDefer<TSource, TCombine, TResult>(this DeferredTask<Maybe<TSource>> source, DeferredTask<Maybe<TCombine>> other, Func<TSource, TCombine, CancellationToken, Task<TResult>> select, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(other);
        ArgumentNullException.ThrowIfNull(select);

        return () => CombineCore(source, other, select, cancellation);
    }

    /// <summary>
    /// <para>Combine two <see cref="Maybe{TResult}"/> apply <see cref="Func{TSource, TResult}"/> to create new 
    /// <see cref="Maybe{TResult}"><![CDATA[ Maybe<]]><typeparamref name="TResult"/><![CDATA[> ]]></see></para>
    /// </summary>
    /// <typeparam name="TSource">The type of the element of source</typeparam>
    /// <typeparam name="TCombine">The type of the element of combine</typeparam>
    /// <typeparam name="TResult">The type of the value returned by selector</typeparam>
    /// <param name="source">A left value to invoke a combine</param>
    /// <param name="other">A right value to invoke a combine</param>
    /// <param name="select">A combine function to apply to source element with other</param>
    /// <param name="defaultValueFactory">Default value in case no match</param>
    /// <returns><see cref="Maybe{TResult}"><![CDATA[ Deferred<Maybe<]]><typeparamref name="TResult"/><![CDATA[>> ]]></see> or default value</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/>, <paramref name="select"/> or <paramref name="defaultValueFactory"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Deferred<Maybe<TResult>> TryCombineDefer<TSource, TCombine, TResult>(this Deferred<Maybe<TSource>> source, Maybe<TCombine> other, Func<TSource, TCombine, TResult> select, Func<TResult> defaultValueFactory)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(select);
        ArgumentNullException.ThrowIfNull(defaultValueFactory);

        return () =>
        {
            try
            {
                return CombineCore(source, other, select);
            }
            catch (Exception)
            {
                return defaultValueFactory();
            }
        };
    }

    /// <summary>
    /// <para>Combine two <see cref="Maybe{TResult}"/> apply <see cref="Func{TSource, TResult}"/> to create new 
    /// <see cref="Maybe{TResult}"><![CDATA[ Maybe<]]><typeparamref name="TResult"/><![CDATA[> ]]></see></para>
    /// </summary>
    /// <typeparam name="TSource">The type of the element of source</typeparam>
    /// <typeparam name="TCombine">The type of the element of combine</typeparam>
    /// <typeparam name="TResult">The type of the value returned by selector</typeparam>
    /// <param name="source">A left value to invoke a combine</param>
    /// <param name="other">A right value to invoke a combine</param>
    /// <param name="select">A combine function to apply to source element with other</param>
    /// <param name="defaultValueFactory">Default value in case no match</param>
    /// <returns><see cref="Maybe{TResult}"><![CDATA[ Deferred<Maybe<]]><typeparamref name="TResult"/><![CDATA[>> ]]></see> or default value</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/>, <paramref name="other"/>, <paramref name="select"/> or <paramref name="defaultValueFactory"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Deferred<Maybe<TResult>> TryCombineDefer<TSource, TCombine, TResult>(this Deferred<Maybe<TSource>> source, Deferred<Maybe<TCombine>> other, Func<TSource, TCombine, TResult> select, Func<TResult> defaultValueFactory)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(other);
        ArgumentNullException.ThrowIfNull(select);
        ArgumentNullException.ThrowIfNull(defaultValueFactory);

        return () =>
        {
            try
            {
                return CombineCore(source, other, select);
            }
            catch (Exception)
            {
                return defaultValueFactory();
            }
        };
    }

    /// <summary>
    /// <para>Combine two <see cref="Maybe{TResult}"/> apply <see cref="Func{TSource, TResult}"/> to create new 
    /// <see cref="Maybe{TResult}"><![CDATA[ Maybe<]]><typeparamref name="TResult"/><![CDATA[> ]]></see></para>
    /// </summary>
    /// <typeparam name="TSource">The type of the element of source</typeparam>
    /// <typeparam name="TCombine">The type of the element of combine</typeparam>
    /// <typeparam name="TResult">The type of the value returned by selector</typeparam>
    /// <param name="source">A left value to invoke a combine</param>
    /// <param name="other">A right value to invoke a combine</param>
    /// <param name="select">A combine function to apply to source element with other</param>
    /// <param name="defaultValueFactory">Default value in case no match</param>
    /// <param name="cancellation">A CancellationToken enables cooperative cancellation between threads, thread pool work items, or Task objects</param>
    /// <returns><see cref="Maybe{TResult}"><![CDATA[ Deferred<Maybe<]]><typeparamref name="TResult"/><![CDATA[>> ]]></see> or default value</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/>, <paramref name="select"/> or <paramref name="defaultValueFactory"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DeferredTask<Maybe<TResult>> TryCombineDefer<TSource, TCombine, TResult>(this DeferredTask<Maybe<TSource>> source, Maybe<TCombine> other, Func<TSource, TCombine, CancellationToken, Task<TResult>> select, Func<Task<TResult>> defaultValueFactory, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(select);
        ArgumentNullException.ThrowIfNull(defaultValueFactory);

        return async () =>
        {
            try
            {
                return await CombineCore(source, other, select, cancellation).ConfigureAwait(false);
            }
            catch (Exception)
            {
                return await defaultValueFactory().ConfigureAwait(false);
            }
        };
    }

    /// <summary>
    /// <para>Combine two <see cref="Maybe{TResult}"/> apply <see cref="Func{TSource, TResult}"/> to create new 
    /// <see cref="Maybe{TResult}"><![CDATA[ Maybe<]]><typeparamref name="TResult"/><![CDATA[> ]]></see></para>
    /// </summary>
    /// <typeparam name="TSource">The type of the element of source</typeparam>
    /// <typeparam name="TCombine">The type of the element of combine</typeparam>
    /// <typeparam name="TResult">The type of the value returned by selector</typeparam>
    /// <param name="source">A left value to invoke a combine</param>
    /// <param name="other">A right value to invoke a combine</param>
    /// <param name="select">A combine function to apply to source element with other</param>
    /// <param name="defaultValueFactory">Default value in case no match</param>
    /// <param name="cancellation">A CancellationToken enables cooperative cancellation between threads, thread pool work items, or Task objects</param>
    /// <returns><see cref="Maybe{TResult}"><![CDATA[ Deferred<Maybe<]]><typeparamref name="TResult"/><![CDATA[>> ]]></see> or default value</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/>, <paramref name="other"/>, <paramref name="select"/> or <paramref name="defaultValueFactory"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DeferredTask<Maybe<TResult>> TryCombineDefer<TSource, TCombine, TResult>(this DeferredTask<Maybe<TSource>> source, DeferredTask<Maybe<TCombine>> other, Func<TSource, TCombine, CancellationToken, Task<TResult>> select, Func<Task<TResult>> defaultValueFactory, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(other);
        ArgumentNullException.ThrowIfNull(select);
        ArgumentNullException.ThrowIfNull(defaultValueFactory);

        return async () =>
        {
            try
            {
                return await CombineCore(source, other, select, cancellation).ConfigureAwait(false);
            }
            catch (Exception)
            {
                return await defaultValueFactory().ConfigureAwait(false);
            }
        };
    }

    private static Maybe<TResult> CombineCore<TSource, TCombine, TResult>(Deferred<Maybe<TSource>> source, Maybe<TCombine> other, Func<TSource, TCombine, TResult> select)
    {
        return other.HasValue ? source().Combine(other, select) : Maybe<TResult>.None;
    }

    private static Maybe<TResult> CombineCore<TSource, TCombine, TResult>(Deferred<Maybe<TSource>> source, Deferred<Maybe<TCombine>> other, Func<TSource, TCombine, TResult> select)
    {
        var left = source();

        if (!left.HasValue)
            return Maybe<TResult>.None;

        return left.Combine(other(), select);
    }

    private static async Task<Maybe<TResult>> CombineCore<TSource, TCombine, TResult>(DeferredTask<Maybe<TSource>> source, Maybe<TCombine> other, Func<TSource, TCombine, CancellationToken, Task<TResult>> select, CancellationToken cancellation)
    {
        if (!other.HasValue)
            return Maybe<TResult>.None;

        var left = await source().ConfigureAwait(false);

        return left.HasValue
            ? await select(left.Value, other.Value, cancellation).ConfigureAwait(false)
            : Maybe<TResult>.None;
    }

    private static async Task<Maybe<TResult>> CombineCore<TSource, TCombine, TResult>(DeferredTask<Maybe<TSource>> source, DeferredTask<Maybe<TCombine>> other, Func<TSource, TCombine, CancellationToken, Task<TResult>> select, CancellationToken cancellation)
    {
        var left = await source().ConfigureAwait(false);

        if (!left.HasValue)
            return Maybe<TResult>.None;

        var right = await other().ConfigureAwait(false);

        return right.HasValue
            ? await select(left.Value, right.Value, cancellation).ConfigureAwait(false)
            : Maybe<TResult>.None;
    }
}
