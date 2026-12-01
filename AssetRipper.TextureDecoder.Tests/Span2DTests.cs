namespace AssetRipper.TextureDecoder.Tests;

public sealed class Span2DTests
{
	[TestCase(2, 0)]
	[TestCase(-1, 1)]
	[TestCase(0, 2)]
	[TestCase(0, -1)]
	public void RejectsOutOfBoundsCoordinates(int x, int y)
	{
		int[] data = [1, 2, 3, 4];

		Assert.That(() => _ = new ReadOnlySpan2D<int>(data, 2, 2)[x, y], Throws.TypeOf<IndexOutOfRangeException>());
		Assert.That(() => _ = new Span2D<int>(data, 2, 2)[x, y], Throws.TypeOf<IndexOutOfRangeException>());
		Assert.That(() => new Span2D<int>(data, 2, 2)[x, y] = 0, Throws.TypeOf<IndexOutOfRangeException>());
		Assert.That(data, Is.EqualTo(new[] { 1, 2, 3, 4 }));
	}
}
