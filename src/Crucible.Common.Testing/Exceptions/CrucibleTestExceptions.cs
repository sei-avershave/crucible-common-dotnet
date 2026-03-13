// Copyright 2025 Carnegie Mellon University. All Rights Reserved.
// Released under a MIT (SEI)-style license. See LICENSE.md in the project root for license information.

namespace Crucible.Common.Testing;

public abstract class CrucibleTestException(string message) : Exception(message);

public class CrucibleTestSetupException(string message) : CrucibleTestException(message);

public class CrucibleTestAssertionException(string message) : CrucibleTestException(message);
