using BenchmarkDotNet.Running;
using RsaService.Benchmarks;

BenchmarkRunner.Run<MultiplicationBenchmarks>(args: args);
