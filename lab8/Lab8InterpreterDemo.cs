using System;
using System.Collections.Generic;

namespace PowerShellTerminal.Lab8
{
    public class Lab8InterpreterDemo
    {
        public static void Run()
        {
            var context = new PipelineContext();
            context.RegisterCmdlet("Get-Process", () => new List<PsObject>
            {
                new PsObject(("Name", "pwsh"), ("Id", 4120), ("CPU", 12.53), ("WorkingSetMB", 96)),
                new PsObject(("Name", "explorer"), ("Id", 1544), ("CPU", 48.10), ("WorkingSetMB", 182)),
                new PsObject(("Name", "Code"), ("Id", 7360), ("CPU", 230.75), ("WorkingSetMB", 512)),
                new PsObject(("Name", "svchost"), ("Id", 980), ("CPU", 3.20), ("WorkingSetMB", 24)),
                new PsObject(("Name", "sqlservr"), ("Id", 2210), ("CPU", 75.00), ("WorkingSetMB", 640)),
                new PsObject(("Name", "notepad"), ("Id", 6012), ("CPU", 0.42), ("WorkingSetMB", 14))
            });
            context.RegisterCmdlet("Get-Service", () => new List<PsObject>
            {
                new PsObject(("Name", "WinRM"), ("Status", "Running"), ("StartType", "Automatic")),
                new PsObject(("Name", "Spooler"), ("Status", "Stopped"), ("StartType", "Manual")),
                new PsObject(("Name", "W32Time"), ("Status", "Running"), ("StartType", "Manual")),
                new PsObject(("Name", "wuauserv"), ("Status", "Stopped"), ("StartType", "Manual"))
            });

            var interpreter = new PipelineInterpreter(context);
            string[] commands =
            {
                "Get-Process | Where-Object CPU -gt 10 | Sort-Object CPU -Descending | Select-Object Name,CPU -First 3",
                "Get-Process | Where-Object { $_.WorkingSetMB -lt 100 -and $_.Name -like 's*' }",
                "Get-Service | Where-Object Status -eq Running | Select-Object Name,StartType",
                "Get-Process | Sort-Object Name | Select-Object Name,Id -First 2",
                "Get-Process | Where-Object CPU -between 1",
                "Get-Item | Select-Object Name"
            };

            foreach (string command in commands)
            {
                Console.WriteLine($"PS> {command}");
                Console.WriteLine(interpreter.Execute(command));
                Console.WriteLine();
            }

            IPipelineExpression tree = new PipelineParser()
                .Parse("Get-Process | ? { $_.CPU -ge 50 -or $_.Name -eq pwsh } | sort Id");
            Console.WriteLine("Відновлений з AST вираз:");
            Console.WriteLine(tree.ToSource());
        }
    }
}
