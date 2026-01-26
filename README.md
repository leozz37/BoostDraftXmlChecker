# BoostDraft XML Validator

[![.NET](https://github.com/leozz37/BoostDraftXmlChecker/actions/workflows/dotnet.yml/badge.svg)](https://github.com/leozz37/BoostDraftXmlChecker/actions/workflows/dotnet.yml)

This is a simple console application that validates XML-like strings according to a simplified set of rules. This project was created as part of a coding assignment.

## Content

1. [Description](#description)
2. [Requirements](#requirements)
3. [Building](#bui)
4. [Running](#running)
5. [Tests](#tests)

## Description

The validator checks whether a given XML string is structurally valid based on the following rules:

- Each opening tag must have a corresponding closing tag.
- Tags must be properly nested.
- A tag is considered matched only if the full tag string is identical in both opening and closing tags.
- Attributes are treated as part of the tag name.
- Malformed or incomplete tags invalidate the input.

The implementation does not use any XML libraries or regular expressions and processes the input in a single pass.

## Requirements

- .NET 9 (LTS)
- C# 10

## Building

To build this project, run the following:

```bash
dotnet build
```

And run the binary like this:

```bash
./src/BoostDraftXmlChecker/bin/Debug/net9.0/BoostDraftXmlChecker "<Design><Code>hello</Code></Design>"
````

## Running

Valid
```bash
dotnet run --project src/BoostDraftXmlChecker "<Design><Code>hello world</Code></Design>"
```

Invalid
```bash
dotnet run --project src/BoostDraftXmlChecker "<People><Design><Code>hello world</People></Code></Design>"
```

## Tests

To run the unit tests, do the following:

```bash
dotnet test
```

If everything goes well, you should see the succeed result like this:

![Test Result](./docs/images/tests_result.png)
