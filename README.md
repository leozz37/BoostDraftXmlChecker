# Boost Draft XML Validator

[![.NET](https://github.com/leozz37/BoostDraftXmlChecker/actions/workflows/dotnet.yml/badge.svg)](https://github.com/leozz37/BoostDraftXmlChecker/actions/workflows/dotnet.yml)

This is a simple console application that validates XML-like strings according to a simplified set of rules. This project was created as part of a coding assignment.

## Content

1. [Description](#description)
2. [Requirements](#requirements)
3. [Building](#bui)
4. [Running](#running)
5. [Tests](#tests)
6. [Contact](#contact)

## Description

The validator checks whether a given XML string is structurally valid based on the following rules:

- Each opening tag must have a corresponding closing tag.
- Tags must be properly nested.
- A tag is considered matched only if the full tag string is identical in both opening and closing tags.
- Attributes are treated as part of the tag name.
- Malformed or incomplete tags invalidate the input.
- *PS: this is not a XML file validator, only a tag checker.* 

The implementation does not use any XML libraries or regular expressions and processes the input in a single pass.

Please refer to the [docs](./docs/) directory for more details about the project.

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

To run a Valid result:

```bash
dotnet run --project src/BoostDraftXmlChecker "<Design><Code>hello world</Code></Design>"
```

![Run Result](./docs/images/valid_result.png)

To run a Invalid result:

```bash
dotnet run --project src/BoostDraftXmlChecker "<People><Design><Code>hello world</People></Code></Design>"
```

![Run Result](./docs/images/invalid_result.png)

## Tests

To run the unit tests, do the following:

```bash
dotnet test
```

If everything goes well, you should see the succeed result like this:

![Test Result](./docs/images/tests_result.png)

## Contact

Please, feel free to contact me:

- Email: leonardoaugusto287@gmail.com
- Phone: +55 (41)99816-3261
- LinkedIn: https://www.linkedin.com/in/leonardoaugustolima/
