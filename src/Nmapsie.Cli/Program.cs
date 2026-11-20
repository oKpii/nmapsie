// See https://aka.ms/new-console-template for more information

using Nmapsie.Core;
using Nmapsie.Core.Execution;

Console.WriteLine("Hello, World!");


NmapRunner runner = new NmapRunner();
runner.FastScan("172.19.0.2");