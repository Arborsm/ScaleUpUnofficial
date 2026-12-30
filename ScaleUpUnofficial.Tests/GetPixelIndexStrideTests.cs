using ScaleUpUnofficial;
using Xunit;

namespace ScaleUpUnofficial.Tests;

/// <summary>农夫贴图倍率换算: 原版 288x672 为 1 倍,安卓补边不改变原版倍率。</summary>
public class GetPixelIndexStrideTests
{
    [Fact]
    public void VanillaTexture_ReturnsOne()
    {
        Assert.Equal(1, HarmonyPatches.GetPixelIndexStride(288 * 672));
    }

    [Fact]
    public void AndroidPaddedVanillaTexture_UsesUnscaledPalette()
    {
        Assert.Equal(1, HarmonyPatches.GetPixelIndexStride(512 * 1024, (512, 1024)));
    }

    [Fact]
    public void SamePixelCountWithoutAndroidPadding_KeepsExistingEstimate()
    {
        Assert.Equal(2, HarmonyPatches.GetPixelIndexStride(512 * 1024));
        Assert.Equal(2, HarmonyPatches.GetPixelIndexStride(512 * 1024, (1024, 512)));
    }

    [Fact]
    public void MismatchedPixelBuffer_KeepsExistingEstimate()
    {
        Assert.Equal(2, HarmonyPatches.GetPixelIndexStride(576 * 1344, (512, 1024)));
    }

    [Theory]
    [InlineData(288, 672, 1)]
    [InlineData(576, 1344, 2)]
    [InlineData(1152, 2688, 4)]
    public void AndroidUnpaddedTexture_UsesActualScale(int width, int height, int expected)
    {
        Assert.Equal(expected, HarmonyPatches.GetPixelIndexStride(width * height, (width, height)));
    }

    [Fact]
    public void TwoXTexture_ReturnsTwo()
    {
        Assert.Equal(2, HarmonyPatches.GetPixelIndexStride(576 * 1344));
    }

    [Fact]
    public void FourXTexture_ReturnsFour()
    {
        Assert.Equal(4, HarmonyPatches.GetPixelIndexStride(1152 * 2688));
    }

    [Fact]
    public void BelowOrEqualToVanilla_ReturnsOne()
    {
        Assert.Equal(1, HarmonyPatches.GetPixelIndexStride(0));
        Assert.Equal(1, HarmonyPatches.GetPixelIndexStride(1));
        Assert.Equal(1, HarmonyPatches.GetPixelIndexStride(193537));
    }
}
