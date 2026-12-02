class IntcodeComputer {
    const int HALT = 99;

    static readonly Dictionary<int, Instruction> INSTRUCTIONS = new() {
        { 1, new Add() },
        { 2, new Multiply() }
    };

    public int Run(string program, int? value1 = null, int? value2 = null) {
        int[] memory = [.. program.Split(',').Select(int.Parse)];
        Test.Log(string.Join(',', memory));
        if (value1.HasValue) {
            memory[1] = value1.Value;
        }
        if (value2.HasValue) {
            memory[2] = value2.Value;
        }
        var pointer = 0;
        while (memory[pointer] != HALT) {
            int opcode = memory[pointer++] % 100;
            if (!INSTRUCTIONS.TryGetValue(opcode, out var instruction)) {
                throw new NotImplementedException($"Unknown opcode: {opcode}");
            }
            instruction.Execute(memory, ref pointer);
        }
        Test.Log(string.Join(',', memory));
        return memory[0];
    }
}

abstract class Instruction {
    public abstract void Execute(int[] memory, ref int pointer);
    protected static int ReadNext(int[] memory, ref int pointer) => memory[pointer++];
}

class Add : Instruction {
    public override void Execute(int[] memory, ref int pointer) {
        int a = ReadNext(memory, ref pointer);
        int b = ReadNext(memory, ref pointer);
        int result = ReadNext(memory, ref pointer);
        memory[result] = memory[a] + memory[b];
        Test.Log((memory[result], "Add"), 1);
    }
}

class Multiply : Instruction {
    public override void Execute(int[] memory, ref int pointer) {
        int a = ReadNext(memory, ref pointer);
        int b = ReadNext(memory, ref pointer);
        int result = ReadNext(memory, ref pointer);
        memory[result] = memory[a] * memory[b];
        Test.Log((memory[result], "Multiply"), 1);
    }
}
