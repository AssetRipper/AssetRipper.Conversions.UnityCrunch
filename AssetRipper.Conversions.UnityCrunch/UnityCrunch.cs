using AssetRipper.Conversions.UnityCrunch.Enumerations;
using AssetRipper.Conversions.UnityCrunch.Structures;
using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace AssetRipper.Conversions.UnityCrunch;

public static partial class UnityCrunch
{
	public const int MaxFaces = (int)crn_limits.cCRNMaxFaces;

	public const int MaxLevels = (int)crn_limits.cCRNMaxLevels;

	/// <summary>
	/// Decompresses a single mip level from <paramref name="input"/>.
	/// </summary>
	public static unsafe bool TryDecompressLevel(ReadOnlySpan<byte> input, int levelIndex,
		[NotNullWhen(true)] out byte[]? output)
	{
		if (levelIndex < 0)
		{
			return False(out output);
		}

		if (input.Length == 0)
		{
			if (levelIndex != 0)
			{
				return False(out output);
			}

			output = [];
			return true;
		}

		fixed (byte* pInput = input)
		{
			if (!TryGetTextureInfo(pInput, input.Length, out crnd_crn_texture_info textureInfo))
			{
				return False(out output);
			}

			if (!IsValidTextureInfo(textureInfo) || levelIndex >= textureInfo.m_levels)
			{
				return False(out output);
			}

			void* context = crnd_unpack_begin(pInput, input.Length);
			if (context is null)
			{
				return False(out output);
			}

			LevelLayout layout = GetLevelLayout(textureInfo, levelIndex);
			byte[] result = new byte[layout.FaceSize * textureInfo.m_faces];
			byte** pResultArray = stackalloc byte*[MaxFaces];

			fixed (byte* pResult = result)
			{
				if (!TryUnpackLevel(context, pResultArray, pResult, layout.FaceSize, 
					textureInfo.m_faces, layout, levelIndex))
				{
					crnd_unpack_end(context);
					return False(out output);
				}
			}

			crnd_unpack_end(context);
			output = result;
		}

		return true;
	}

	/// <summary>
	/// Decompresses every mip level from <paramref name="input"/>.
	/// </summary>
	public static unsafe bool TryDecompress(ReadOnlySpan<byte> input, [NotNullWhen(true)] out byte[]? output)
	{
		if (input.Length == 0)
		{
			output = [];
			return true;
		}

		fixed (byte* pInput = input)
		{
			if (!TryGetTextureInfo(pInput, input.Length, out crnd_crn_texture_info textureInfo))
			{
				return False(out output);
			}

			if (!IsValidTextureInfo(textureInfo))
			{
				return False(out output);
			}

			void* context = crnd_unpack_begin(pInput, input.Length);
			if (context is null)
			{
				return False(out output);
			}

			int completeImageSize = CalculateCompleteImageSize(textureInfo);
			byte[] result = new byte[completeImageSize * textureInfo.m_faces];
			byte** pResultArray = stackalloc byte*[MaxFaces];

			fixed (byte* pResult = result)
			{
				int offset = 0;
				for (int levelIndex = 0; levelIndex < textureInfo.m_levels; levelIndex++)
				{
					LevelLayout layout = GetLevelLayout(textureInfo, levelIndex);
					if (!TryUnpackLevel(context, pResultArray, pResult + offset, completeImageSize,
						textureInfo.m_faces, layout, levelIndex))
					{
						crnd_unpack_end(context);
						return False(out output);
					}

					offset += layout.FaceSize;
				}
			}

			crnd_unpack_end(context);
			output = result;
		}

		return true;
	}

	private static unsafe bool TryGetTextureInfo(byte* pInput, int inputLength, out crnd_crn_texture_info textureInfo)
	{
		crnd_crn_texture_info info = default;
		info.m_struct_size = sizeof(crnd_crn_texture_info);
		bool result = crnd_get_texture_info(pInput, inputLength, &info);
		if (result)
		{
			Debug.Assert(info.m_bytes_per_block == crnd_get_bytes_per_dxt_block(info.m_format));
		}

		textureInfo = info;
		return result;
	}

	private static bool IsValidTextureInfo(in crnd_crn_texture_info textureInfo)
		=> textureInfo is { m_levels: >= 1 and <= MaxLevels, m_faces: >= 1 and <= MaxFaces };

	private static LevelLayout GetLevelLayout(in crnd_crn_texture_info textureInfo, int levelIndex)
	{
		int width = int.Max(1, textureInfo.m_width >> levelIndex);
		int height = int.Max(1, textureInfo.m_height >> levelIndex);
		int blocksX = (width + 3) >> 2;
		int blocksY = (height + 3) >> 2;
		int rowPitch = blocksX * textureInfo.m_bytes_per_block;
		return new LevelLayout(rowPitch, rowPitch * blocksY);
	}

	private static int CalculateCompleteImageSize(in crnd_crn_texture_info textureInfo)
	{
		int totalSize = 0;
		for (int levelIndex = 0; levelIndex < textureInfo.m_levels; levelIndex++)
		{
			totalSize += GetLevelLayout(textureInfo, levelIndex).FaceSize;
		}
		return totalSize;
	}

	private static unsafe bool TryUnpackLevel(void* context, byte** pResultArray, byte* pResult, int faceStride,
		int faceCount, LevelLayout layout, int levelIndex)
	{
		new Span<nint>(pResultArray, MaxFaces).Clear();
		for (int i = 0; i < faceCount; i++)
		{
			pResultArray[i] = pResult + i * faceStride;
		}

		return crnd_unpack_level(context, pResultArray, layout.FaceSize, layout.RowPitch, levelIndex);
	}

	private static bool False([NotNullWhen(true)] out byte[]? output)
	{
		output = null;
		return false;
	}

	private readonly struct LevelLayout
	{
		public LevelLayout(int rowPitch, int faceSize)
		{
			RowPitch = rowPitch;
			FaceSize = faceSize;
		}

		public int RowPitch { get; }

		public int FaceSize { get; }
	}
}
