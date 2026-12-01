using AssetRipper.TextureDecoder.Rgb.Formats;

namespace AssetRipper.TextureDecoder.Tests
{
	public sealed class DxtTests
	{
		[Test]
		public void DecompressDXT1UsesTransparentBlackForFourthColor()
		{
			byte[] block = [0x1F, 0, 0, 0xF8, 0x0B, 0, 0, 0];

			int bytesRead = Dxt.DxtDecoder.DecompressDXT1<ColorRGBA<byte>, byte>(block, 2, 1, out byte[] output);

			Assert.That(bytesRead, Is.EqualTo(block.Length));
			Assert.That(output, Is.EqualTo(new byte[] { 0, 0, 0, 0, 127, 0, 127, 255 }));
		}

		[TestCase(false, false)]
		[TestCase(false, true)]
		[TestCase(true, false)]
		[TestCase(true, true)]
		public void DecompressDXT3AndDXT5AlwaysUseFourColors(bool interpolatedAlpha, bool equalEndpoints)
		{
			byte[] block = new byte[16];
			block[0] = 0xFF;
			block[8] = 0x1F;
			block[10] = equalEndpoints ? (byte)0x1F : (byte)0;
			block[11] = equalEndpoints ? (byte)0 : (byte)0xF8;
			block[12] = 0x0E; // Color indices 2 and 3.

			int bytesRead = interpolatedAlpha
				? Dxt.DxtDecoder.DecompressDXT5<ColorRGBA<byte>, byte>(block, 2, 1, out byte[] output)
				: Dxt.DxtDecoder.DecompressDXT3<ColorRGBA<byte>, byte>(block, 2, 1, out output);

			Assert.That(bytesRead, Is.EqualTo(block.Length));
			Assert.That(output, Is.EqualTo(equalEndpoints
				? new byte[] { 0, 0, 255, 255, 0, 0, 255, 255 }
				: new byte[] { 85, 0, 170, 255, 170, 0, 85, 255 }));
		}

		[Test]
		public void DecompressDXT1Test()
		{
			ReadOnlySpan<byte> data = File.ReadAllBytes(TestFileFolders.DxtTestFiles + "test.dxt1");
			int totalBytesRead = 0;
			foreach (int size in new int[] { 256, 128, 64, 32, 16, 8, 4, 2, 1 }) //mip maps
			{
				int bytesRead = Dxt.DxtDecoder.DecompressDXT1<ColorBGRA<byte>, byte>(data.Slice(totalBytesRead), size, size, out _);
				totalBytesRead += bytesRead;
			}
			Assert.That(totalBytesRead, Is.EqualTo(data.Length));
		}

		[Test]
		public void DecompressDXT3Test()
		{
			ReadOnlySpan<byte> data = File.ReadAllBytes(TestFileFolders.DxtTestFiles + "test.dxt3");
			int totalBytesRead = 0;
			foreach (int size in new int[] { 256, 128, 64, 32, 16, 8, 4, 2, 1 }) //mip maps
			{
				int bytesRead = Dxt.DxtDecoder.DecompressDXT3<ColorBGRA<byte>, byte>(data.Slice(totalBytesRead), size, size, out _);
				totalBytesRead += bytesRead;
			}
			Assert.That(totalBytesRead, Is.EqualTo(data.Length));
		}

		[Test]
		public void DecompressDXT5Test()
		{
			ReadOnlySpan<byte> data = File.ReadAllBytes(TestFileFolders.DxtTestFiles + "test.dxt5");
			int totalBytesRead = 0;
			foreach (int size in new int[] { 256, 128, 64, 32, 16, 8, 4, 2, 1 }) //mip maps
			{
				int bytesRead = Dxt.DxtDecoder.DecompressDXT5<ColorBGRA<byte>, byte>(data.Slice(totalBytesRead), size, size, out _);
				totalBytesRead += bytesRead;
			}
			Assert.That(totalBytesRead, Is.EqualTo(data.Length));
		}
	}
}
