# Feature Readiness Assessment Implementation Plan (.NET/Semantic Kernel)

## Overview

C# .NET 10 implementation of the Feature Readiness Assessment System. See [DESIGN.md](DESIGN.md) for more about **what** this system does and **why** design decisions were made.

This document covers **how** to build the agent in C# - specific packages, project structure, testing approach, and implementation details.  

## Implementation Goals

- Clear, readable C# .NET code that shows exactly what's happening
- Multi-provider support (starting with Gemini)
- OpenTelemetry observability
- Context window management
- Retry mechanism with exponential backoff
- Tool calling foundation
- Interaction persistence
- Basic reasoning and evaluations

## Implementation Constitution

- Clear, readable C# .NET code that shows exactly what's happening
- Use standard .NET dependency injection and abstraction (Interfaces)
- Place tests in the test project mirroring the source structure
- Use standard xUnit testing practices
- Use standard `dotnet` tools for dependencies
- Maintain zero build warnings and follow EN-NZ spelling conventions

## Implementation Steps

The recommended order of implementation is defined in [STEPS.md](STEPS.md). The phases of implementation defined later in this document align with these progression of steps.

## Technology Stack

- **C# .NET 10** with async/await
- **Semantic Kernel** as the agentic framework
- **Google Gemini** as the LLM provider
- **OpenTelemetry** for traces and metrics (exported to Langfuse)
- **Polly** for resilience (retries, timeouts)
- **xUnit** for testing

<instructions_for_ai_assistant>
Read @DESIGN.md and @STEPS.md. Complete the rest of this document with implementation steps that align to these design principles. The design allows for flexibility in certain areas. When you have multiple options, ask the user what their preference is - do not make assumptions or fundamental design decisions on your own.
</instructions_for_ai_assistant>
