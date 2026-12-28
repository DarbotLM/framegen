# FrameGen Native (F#)

`FrameGen.Native` is the ground-up F# implementation of FrameGen's portable native core. It
currently provides feature parity for the existing Rust core's version parsing, platform/package
matching, GitHub release validation, and preferred-asset selection. The console is built with
Native AOT so the same release fixture can be measured without a JIT runtime.

Run the parity tests from the repository root:

```text
dotnet run --project fsharp/FrameGen.Native.Tests -- \
  crates/core/tests/fixtures/framegen-release.json
```

Benchmark the F# parser and selector:

```text
dotnet run -c Release --project fsharp/FrameGen.Native.Bench -- \
  crates/core/tests/fixtures/framegen-release.json DarbotLM/framegen framegen 1000
```

Publish a native executable:

```text
dotnet publish fsharp/FrameGen.Native.Bench -c Release -r linux-x64
```

The F# core deliberately has no NuGet application dependencies. Desktop installation, the UI,
packaging, themes, and operating-system integrations remain the Rust implementation today; parity
must be extended through those layers before benchmark results cover more than release processing.
