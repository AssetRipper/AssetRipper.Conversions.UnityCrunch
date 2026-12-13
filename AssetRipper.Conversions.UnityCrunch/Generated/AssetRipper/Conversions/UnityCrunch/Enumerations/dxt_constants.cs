using AssetRipper.Conversions.UnityCrunch.Helpers;

namespace AssetRipper.Conversions.UnityCrunch.Enumerations;

[MangledName(".?AW4dxt_constants@crnd@@")]
[DemangledName("enum crnd::dxt_constants")]
public enum dxt_constants
{
	cDXTBlockShift = 2,
	cDXTBlockSize = 4,
	cDXT1BytesPerBlock = 8,
	cDXT5NBytesPerBlock = 16,
	cDXT1SelectorBits = cDXTBlockShift,
	cDXT1SelectorValues = cDXTBlockSize,
	cDXT1SelectorMask = 3,
	cDXT5SelectorBits = cDXT1SelectorMask,
	cDXT5SelectorValues = cDXT1BytesPerBlock,
	cDXT5SelectorMask = 7
}
