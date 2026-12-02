class IntcodeComputer {
    const int HALT = 99;

    static readonly Dictionary<int, IInstruction> INSTRUCTIONS = new() {
        { 1, new Add() },
        { 2, new Multiply() },
        { 3, new ReadConsole() },
        { 4, new WriteConsole() },
    };

    public int[] Memory { get; private set; } = null!;
    int pointer;

    public int Run(string program, int? value1 = null, int? value2 = null) {
        Memory = [.. program.Split(',').Select(int.Parse)];
        Test.Log(string.Join(',', Memory));
        if (value1.HasValue) {
            Memory[1] = value1.Value;
        }
        if (value2.HasValue) {
            Memory[2] = value2.Value;
        }
        pointer = 0;
        while (Memory[pointer] != HALT) {
            int next = ReadNext();
            int opcode = next % 100;
            if (!INSTRUCTIONS.TryGetValue(opcode, out var instruction)) {
                throw new NotImplementedException($"Unknown opcode: {opcode}");
            }
            int parameterModes = next / 100;
            instruction.Execute(this, ref parameterModes);
        }
        Test.Log(string.Join(',', Memory));
        return Memory[0];
    }

    public int ReadNext() => Memory[pointer++];

    public int ReadNext(ref int parameterModes) {
        int mode = parameterModes % 10;
        parameterModes /= 10;
        int next = ReadNext();
        return mode == ParameterModes.POSITION ? Memory[next] : next;
    }
}

// todo: use enum later?
static class ParameterModes {
    public const int POSITION = 0;
    public const int IMMEDIATE = 1;
}

interface IInstruction {
    void Execute(IntcodeComputer computer, ref int parameterModes);
}

class Add : IInstruction {
    void IInstruction.Execute(IntcodeComputer computer, ref int parameterModes) {
        int a = computer.ReadNext(ref parameterModes);
        int b = computer.ReadNext(ref parameterModes);
        int result = computer.ReadNext();
        computer.Memory[result] = a + b;
        Test.Log((computer.Memory[result], "Add"), 1);
    }
}

class Multiply : IInstruction {
    void IInstruction.Execute(IntcodeComputer computer, ref int parameterModes) {
        int a = computer.ReadNext(ref parameterModes);
        int b = computer.ReadNext(ref parameterModes);
        int result = computer.ReadNext();
        computer.Memory[result] = a * b;
        Test.Log((computer.Memory[result], "Multiply"), 1);
    }
}

class ReadConsole : IInstruction {
    public void Execute(IntcodeComputer computer, ref int parameterModes) {
        int result = computer.ReadNext();
        computer.Memory[result] = int.Parse(Console.ReadLine()!);
    }
}

class WriteConsole : IInstruction {
    public void Execute(IntcodeComputer computer, ref int parameterModes) {
        int value = computer.ReadNext(ref parameterModes);
        Console.WriteLine(value);
    }
}
