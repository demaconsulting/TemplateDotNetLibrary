namespace TemplateDotNetLibrary;

/// <summary>
///     Template greeting library: <c>Demo</c> produces greetings such as <c>Hello, World!</c> from a default or a
///     custom prefix. Start at <c>Demo</c>; <c>Demo.DemoMethod</c> builds a greeting for a name and
///     <c>Demo.Prefix</c> reports the prefix an instance uses.
/// </summary>
/// <remarks>
///     <para>
///         Key rules: a <c>Demo</c> instance is immutable after construction and therefore thread-safe. A null or
///         empty prefix or name is rejected with a standard argument exception.
///     </para>
///     <para>
///         This namespace documentation is a template placeholder; replace it with the overview of the real library
///         namespace, one <c>NamespaceDoc</c> class per public namespace.
///     </para>
/// </remarks>
/// <example>
///     Greet with the default prefix and with a custom prefix.
///     <code language="csharp">
/// using System;
/// using TemplateDotNetLibrary;
///
/// var demo = new Demo();
/// Console.WriteLine(demo.DemoMethod("World")); // Hello, World!
///
/// var custom = new Demo("Hi");
/// Console.WriteLine(custom.DemoMethod("Alice")); // Hi, Alice!
/// </code>
/// </example>
internal static class NamespaceDoc
{
}
