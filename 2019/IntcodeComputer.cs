class IntcodeComputer {
    const int HALT = 99;

    static readonly Dictionary<int, IInstruction> INSTRUCTIONS = new() {
        { 1, new Add() },
        { 2, new Multiply() }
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
            int opcode = ReadNext() % 100;
            if (!INSTRUCTIONS.TryGetValue(opcode, out var instruction)) {
                throw new NotImplementedException($"Unknown opcode: {opcode}");
            }
            instruction.Execute(this);
        }
        Test.Log(string.Join(',', Memory));
        return Memory[0];
    }

    public int ReadNext() => Memory[pointer++];
}

interface IInstruction {
    void Execute(IntcodeComputer computer);
}

class Add : IInstruction {
    void IInstruction.Execute(IntcodeComputer computer) {
        int a = computer.ReadNext();
        int b = computer.ReadNext();
        int result = computer.ReadNext();
        computer.Memory[result] = computer.Memory[a] + computer.Memory[b];
        Test.Log((computer.Memory[result], "Add"), 1);
    }
}

class Multiply : IInstruction {
    void IInstruction.Execute(IntcodeComputer computer) {
        int a = computer.ReadNext();
        int b = computer.ReadNext();
        int result = computer.ReadNext();
        computer.Memory[result] = computer.Memory[a] * computer.Memory[b];
        Test.Log((computer.Memory[result], "Multiply"), 1);
    }
}
