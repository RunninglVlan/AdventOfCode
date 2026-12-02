class IntcodeComputer {
    const int HALT = 99;

    readonly Dictionary<int, IInstruction> instructions = new() {
        { 1, new Add() },
        { 2, new Multiply() },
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
            int opcode = memory[pointer] % 100;
            if (!instructions.TryGetValue(opcode, out var instruction)) {
                throw new NotImplementedException($"Unknown opcode: {opcode}");
            }
            instruction.Execute(memory, ref pointer);
            pointer++;
        }
        Test.Log(string.Join(',', memory));
        return memory[0];
    }
}

interface IInstruction {
    void Execute(int[] memory, ref int pointer);
}

class Add : IInstruction {
    void IInstruction.Execute(int[] memory, ref int pointer) {
        int a = memory[++pointer];
        int b = memory[++pointer];
        int result = memory[++pointer];
        memory[result] = memory[a] + memory[b];
        Test.Log((memory[result], "Add"), 1);
    }
}

class Multiply : IInstruction {
    void IInstruction.Execute(int[] memory, ref int pointer) {
        int a = memory[++pointer];
        int b = memory[++pointer];
        int result = memory[++pointer];
        memory[result] = memory[a] * memory[b];
        Test.Log((memory[result], "Multiply"), 1);
    }
}
