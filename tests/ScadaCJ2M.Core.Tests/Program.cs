using ScadaCJ2M.Core.Plc;

static void AssertEqual<T>(T expected, T actual, string name)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException($"{name}: expected '{expected}', actual '{actual}'.");
    }
}

static void AssertTrue(bool condition, string name)
{
    if (!condition)
    {
        throw new InvalidOperationException($"{name}: expected true.");
    }
}

static void AssertThrows<TException>(Action action, string name)
    where TException : Exception
{
    try
    {
        action();
    }
    catch (TException)
    {
        return;
    }

    throw new InvalidOperationException($"{name}: expected exception {typeof(TException).Name}.");
}

var cio = PlcAddressParser.Parse("CIO100.00");
AssertEqual(MemoryArea.Cio, cio.Area, "CIO area");
AssertEqual(100, cio.WordAddress, "CIO word address");
AssertEqual(0, cio.BitIndex, "CIO bit index");
AssertEqual("CIO100.00", cio.ToString(), "CIO ToString");

var work = PlcAddressParser.Parse("w10.01");
AssertEqual(MemoryArea.Work, work.Area, "W area");
AssertEqual(10, work.WordAddress, "W word address");
AssertEqual(1, work.BitIndex, "W bit index");

var holding = PlcAddressParser.Parse("H20.15");
AssertEqual(MemoryArea.Holding, holding.Area, "H area");
AssertEqual(20, holding.WordAddress, "H word address");
AssertEqual(15, holding.BitIndex, "H bit index");

var dm = PlcAddressParser.Parse("D100");
AssertEqual(MemoryArea.DataMemory, dm.Area, "D area");
AssertEqual(100, dm.WordAddress, "D word address");
AssertEqual<int?>(null, dm.BitIndex, "D bit index");

AssertThrows<FormatException>(() => PlcAddressParser.Parse("X1"), "invalid area");
AssertThrows<FormatException>(() => PlcAddressParser.Parse("W1.16"), "invalid high bit");
AssertThrows<FormatException>(() => PlcAddressParser.Parse("D"), "missing word");
AssertTrue(!PlcAddressParser.IsValidForDataType(cio, PlcDataType.Word, out _), "word cannot use bit address");
AssertTrue(PlcAddressParser.IsValidForDataType(cio, PlcDataType.Bit, out _), "bit accepts bit address");
AssertTrue(!PlcAddressParser.IsValidForDataType(dm, PlcDataType.Bit, out _), "bit requires bit index");

AssertEqual(true, PlcValueConverter.Decode([0x0002], PlcDataType.Bit, new PlcAddress(MemoryArea.Work, 10, 1)), "decode bit true");
AssertEqual(false, PlcValueConverter.Decode([0x0002], PlcDataType.Bit, new PlcAddress(MemoryArea.Work, 10, 2)), "decode bit false");
AssertEqual((ushort)0x1234, PlcValueConverter.Decode([0x1234], PlcDataType.Word), "decode word");
AssertEqual((short)-1, PlcValueConverter.Decode([0xFFFF], PlcDataType.Int), "decode int");
AssertEqual((ushort)65535, PlcValueConverter.Decode([0xFFFF], PlcDataType.UInt), "decode uint");
AssertEqual(0x12345678, PlcValueConverter.Decode([0x1234, 0x5678], PlcDataType.DInt), "decode dint");
AssertEqual(1234, PlcValueConverter.Decode([0x1234], PlcDataType.Bcd), "decode bcd");
AssertEqual("ABCD", PlcValueConverter.Decode([0x4142, 0x4344], PlcDataType.String), "decode string");

var real = (float)PlcValueConverter.Decode([0x3F80, 0x0000], PlcDataType.Real);
AssertTrue(Math.Abs(real - 1.0f) < 0.0001f, "decode real");

AssertEqual((ushort)1, PlcValueConverter.Encode(true, PlcDataType.Bit)[0], "encode bit");
AssertEqual((ushort)0xFFFF, PlcValueConverter.Encode((short)-1, PlcDataType.Int)[0], "encode int");
AssertEqual((ushort)0x1234, PlcValueConverter.Encode(1234, PlcDataType.Bcd)[0], "encode bcd");
AssertEqual((ushort)0x1234, PlcValueConverter.Encode(0x12345678, PlcDataType.DInt)[0], "encode dint high word");
AssertEqual((ushort)0x5678, PlcValueConverter.Encode(0x12345678, PlcDataType.DInt)[1], "encode dint low word");
AssertEqual((ushort)0x3F80, PlcValueConverter.Encode(1.0f, PlcDataType.Real)[0], "encode real high word");
AssertEqual((ushort)0x0000, PlcValueConverter.Encode(1.0f, PlcDataType.Real)[1], "encode real low word");
AssertEqual((ushort)0x4142, PlcValueConverter.Encode("AB", PlcDataType.String)[0], "encode string");

AssertEqual((ushort)0x0004, PlcValueConverter.SetBit(0, 2, true), "set bit");
AssertEqual((ushort)0x0000, PlcValueConverter.SetBit(0x0004, 2, false), "clear bit");
AssertThrows<FormatException>(() => PlcValueConverter.Decode([0x12AF], PlcDataType.Bcd), "invalid bcd");
AssertThrows<ArgumentException>(() => PlcValueConverter.Decode([0x1234], PlcDataType.Real), "real requires two words");
AssertThrows<ArgumentException>(() => PlcValueConverter.Encode("ABCDE", PlcDataType.String, 2), "string too long");

Console.WriteLine("ScadaCJ2M.Core.Tests passed.");
