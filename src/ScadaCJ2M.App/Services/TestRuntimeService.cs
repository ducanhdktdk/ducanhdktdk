using System.Collections.Concurrent;

namespace ScadaCJ2M.App.Services;

public sealed class TestRuntimeService
{
    private readonly ConcurrentDictionary<string, object> _values = new(StringComparer.OrdinalIgnoreCase);

    public TestRuntimeService()
    {
        for (var i = 0; i < 6; i++)
        {
            _values[$"CIO0.{i:00}"] = false;
        }

        for (var i = 0; i < 5; i++)
        {
            _values[$"CIO1.{i:00}"] = false;
        }

        _values["W0"] = (ushort)0;
        _values["W10"] = (ushort)123;
        _values["H0"] = (ushort)0;
        _values["H20"] = (ushort)456;
        _values["D10"] = (short)100;
        _values["D12"] = (ushort)100;
        _values["D20"] = 123456;
        _values["D100"] = 1250.5f;
        _values["D102"] = 25000.0f;
        _values["D104"] = 8200.0f;
        _values["D106"] = 25000.0f;
        _values["D200"] = 980.2f;
        _values["D202"] = 19400.0f;
        _values["D204"] = 6100.0f;
        _values["D206"] = 19400.0f;
        _values["D300"] = 1234;
        _values["D400"] = "TEST";
    }

    public object Read(string address)
    {
        return _values.TryGetValue(address, out var value) ? value : 0;
    }

    public void Write(string address, object value)
    {
        _values[address] = value;
    }

    public void ToggleBit(string address)
    {
        var current = Read(address);
        _values[address] = current is bool bit && !bit;
    }
}
