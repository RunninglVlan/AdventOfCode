class IntcodeComputer {
    const int HALT = 99;

    static readonly Dictionary<int, IInstruction> INSTRUCTIONS = new() {
        { 1, new Add() },
        { 2, new Multiply() },
        { 3, new ReadConsole() },
        { 4, new WriteConsole() },
        { 5, new JumpIfTrue() },
        { 6, new JumpIfFalse() },
        { 7, new LessThan() },
        { 8, new Equals() }
    };

    public int[] Memory { get; private set; } = null!;
    public int Pointer { get; set; }

    public int Run(string program, int? value1 = null, int? value2 = null) {
        Memory = [.. program.Split(',').Select(int.Parse)];
        if (value1.HasValue) {
            Memory[1] = value1.Value;
        }
        if (value2.HasValue) {
            Memory[2] = value2.Value;
        }
        Pointer = 0;
        while (Memory[Pointer] != HALT) {
            int next = ReadNext();
            int opcode = next % 100;
            if (!INSTRUCTIONS.TryGetValue(opcode, out var instruction)) {
                throw new NotImplementedException($"Unknown opcode: {opcode}");
            }
            int parameterModes = next / 100;
            instruction.Execute(this, ref parameterModes);
        }
        return Memory[0];
    }

    public int ReadNext() => Memory[Pointer++];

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
    }
}

class Multiply : IInstruction {
    void IInstruction.Execute(IntcodeComputer computer, ref int parameterModes) {
        int a = computer.ReadNext(ref parameterModes);
        int b = computer.ReadNext(ref parameterModes);
        int result = computer.ReadNext();
        computer.Memory[result] = a * b;
    }
}

class ReadConsole : IInstruction {
    void IInstruction.Execute(IntcodeComputer computer, ref int parameterModes) {
        int result = computer.ReadNext();
        computer.Memory[result] = int.Parse(Console.ReadLine()!);
    }
}

class WriteConsole : IInstruction {
    void IInstruction.Execute(IntcodeComputer computer, ref int parameterModes) {
        int value = computer.ReadNext(ref parameterModes);
        Console.WriteLine(value);
    }
}

class JumpIfTrue : IInstruction {
    void IInstruction.Execute(IntcodeComputer computer, ref int parameterModes) {
        int jump = computer.ReadNext(ref parameterModes);
        int result = computer.ReadNext(ref parameterModes);
        if (jump != 0) {
            computer.Pointer = result;
        }
    }
}

class JumpIfFalse : IInstruction {
    void IInstruction.Execute(IntcodeComputer computer, ref int parameterModes) {
        int jump = computer.ReadNext(ref parameterModes);
        int result = computer.ReadNext(ref parameterModes);
        if (jump == 0) {
            computer.Pointer = result;
        }
    }
}

class LessThan : IInstruction {
    void IInstruction.Execute(IntcodeComputer computer, ref int parameterModes) {
        int a = computer.ReadNext(ref parameterModes);
        int b = computer.ReadNext(ref parameterModes);
        int result = computer.ReadNext();
        computer.Memory[result] = a < b ? 1 : 0;
    }
}

class Equals : IInstruction {
    void IInstruction.Execute(IntcodeComputer computer, ref int parameterModes) {
        int a = computer.ReadNext(ref parameterModes);
        int b = computer.ReadNext(ref parameterModes);
        int result = computer.ReadNext();
        computer.Memory[result] = a == b ? 1 : 0;
    }
}
