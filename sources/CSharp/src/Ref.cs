using System.Runtime.CompilerServices;

namespace Ers
{
    /// <summary>
    /// A <see langword="struct"/> that can store a reference to a value of a specified type.
    /// </summary>
    /// <typeparam name="T">The type of value to reference.</typeparam>
    public readonly ref struct Ref<[NonCopyable] T>
        where T : unmanaged
    {
        /// <summary>
        /// The reference to the target <typeparamref name="T"/> value.
        /// </summary>
        // This field aliases T; it does not copy the non-copyable value.
#pragma warning disable NoCopy01
        private readonly ref T value;
#pragma warning restore NoCopy01

        /// <summary>
        /// Initializes a new instance of the <see cref="Ref{T}"/> struct.
        /// </summary>
        /// <param name="value">The reference to the target <typeparamref name="T"/> value.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ref(ref T value) { this.value = ref value; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Ref{T}"/> struct.
        /// </summary>
        /// <param name="pointer">The pointer to the target value.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe Ref(void* pointer) : this(ref Unsafe.AsRef<T>(pointer)) {}

        /// <summary>
        /// Gets the <typeparamref name="T"/> reference represented by the current <see cref="Ref{T}"/> instance.
        /// </summary>
        public ref T Value
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => ref this.value;
        }
    }
}
