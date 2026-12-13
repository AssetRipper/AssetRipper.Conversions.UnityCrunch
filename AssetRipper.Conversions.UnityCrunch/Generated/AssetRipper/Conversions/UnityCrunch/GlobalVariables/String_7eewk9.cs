using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0FE@HNFCOJOA@?$CI?$CIuint32?$CJ?5reinterpret_cast?$DMuintp@")]
[DemangledName("\"((uint32) reinterpret_cast<uintp\"...")]
[CleanName("String")]
internal static partial class String_7eewk9
{
	[FixedAddressValueType]
	private static InlineArray84_SByte __value;

	public unsafe static InlineArray84_SByte* Pointer => unchecked((InlineArray84_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray84_SByte Value
	{
		get
		{
			return __value;
		}
		set
		{
			__value = value;
		}
	}

	unsafe static String_7eewk9()
	{
		Value = InlineArrayHelper.Create<InlineArray84_SByte, byte>("((uint32) reinterpret_cast<uintptr_t>(p_new) & (CRND_MIN_ALLOC_ALIGNMENT - 1)) == 0\0"u8);
		PointerIndices.Register(Pointer);
	}
}
