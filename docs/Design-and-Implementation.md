# Design and Implementation Notes

## Content

1. [Overview](#overview)
2. [Scope of XML Validation](#scope-of-xml-validation)
3. [Validity of Plain Text Inputs](#validity-of-plain-text-inputs)
4. [High-Level Design](#high-level-design)
5. [Validation Strategy](#validation-strategy)
6. [Error Handling and Assumptions](#error-handling-and-assumptions)
7. [Extensibility Considerations](#extensibility-considerations)
8. [Unit Testing Strategy](#unit-testing-strategy)
9. [Conclusion](#conclusion)

## Overview

This document describes the design decisions, scope, and implementation details of the XML validation console application.

The goal of this project is to validate whether a given input string satisfies a simplified definition of XML correctness, based strictly on tag structure rules provided in the assignment.

The implementation prioritizes:

- Clarity and correctness
- Readability and maintainability
- Explicit handling of edge cases
- Avoidance of unnecessary over-engineering

## Scope of XML Validation

XML validity in this project is defined only in terms of tag structure, according to the following rules:

- Every opening tag must have a corresponding closing tag
- Tags must be properly nested (the tag that starts first must end last)
- An opening tag and a closing tag are considered matched only if their tag strings are identical

No additional XML features are supported, including but not limited to:

- Attribute parsing or normalization
- Self-closing tags
- XML declarations
- Schema or DTD validation

This scope intentionally matches the problem statement and avoids assumptions beyond the given requirements.

## Validity of Plain Text Inputs

A string containing no XML tags (for example, plain text such as "hello world") is considered Valid.

This behavior is intentional. Since validation is applied only to tag structure, an input with no tags does not violate any of the defined rules.

## High-Level Design

The solution is organized as a small, layered structure:

- Parsing layer: Responsible for scanning the input string and extracting XML-like tags.

- Core validation layer: Contains the logic that validates tag pairing and nesting using a stack-based approach.

- Application layer: Handles command-line input, invokes validation logic, and prints the result to standard output.

This separation allows the validation logic to be tested independently from the console application.

## Validation Strategy

The core validation logic uses a stack-based algorithm, which is well-suited for nested structure validation.

High-level steps:

1. Scan the input string from left to right.
2. Identify opening and closing tags.
3. Push opening tags onto a stack.
4. On encountering a closing tag:
    - Ensure the stack is not empty
    - Ensure the closing tag matches the most recent opening tag
5. After processing the entire input, ensure the stack is empty.
6. If any of these conditions fail, the input is considered invalid.

This approach runs in linear time O(n) with respect to the input length and requires linear space in the worst case for deeply nested tags.

## Error Handling and Assumptions

- Malformed tags (e.g. missing closing angle brackets) are treated as invalid.
- Any unmatched opening or closing tag results in an invalid result.
- The validator does not attempt to recover from malformed input; it fails fast when a violation is detected.

These decisions favor correctness and simplicity over permissive parsing.

## Extensibility Considerations

The design allows for future extensions without modifying the core validation algorithm, such as:

- Supporting self-closing tags
- Adding configurable validation rules
- Introducing richer parsing strategies

Configuration-related structures (e.g. validation options) are intentionally isolated to support future enhancements if requirements evolve.

## Unit Testing Strategy

Unit tests focus on validating behavior rather than implementation details.

Test cases include:

- Valid nested tags
- Unclosed tags
- Incorrect nesting
- Inputs with no tags
- Mixed content (text + tags)

Tests are located in a separate test project to ensure clean separation from production code.

## Conclusion

This implementation aims to be minimal, correct, and easy to understand. All behavior is explicitly defined, and no assumptions are made beyond the provided requirements.

The structure is intended to support both immediate correctness and future maintainability.