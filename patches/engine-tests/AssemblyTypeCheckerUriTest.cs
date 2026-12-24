using System;
using System.Collections.Concurrent;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using Moq;
using NUnit.Framework;
using Robust.Shared.ContentPack;
using Robust.Shared.Log;

namespace Robust.Shared.Tests.ContentPack;

[TestFixture]
[Parallelizable(ParallelScope.All)]
[TestOf(typeof(AssemblyTypeChecker))]
internal sealed class AssemblyTypeCheckerUriTest
{
    // A content assembly that derives from Uri can make ToString() differ from the Scheme that was checked.
    [Test]
    public void ContentCannotDeriveFromUri()
    {
        var (ok, log) = Check(typeof(Uri));

        Assert.That(ok, Is.False, log);
        Assert.That(log, Does.Contain("System.Uri"), log);
    }

    // Control: the same assembly without the forbidden base type passes, so the test above fails for the base type.
    [Test]
    public void ContentCanDeriveFromObject()
    {
        var (ok, log) = Check(typeof(object));

        Assert.That(ok, Is.True, log);
    }

    private static (bool Ok, string Log) Check(Type baseType)
    {
        var name = new AssemblyName("Content.UriProbe");
        var builder = new PersistedAssemblyBuilder(name, typeof(object).Assembly);
        var module = builder.DefineDynamicModule("Content.UriProbe");
        var type = module.DefineType("Content.UriProbe.Probe", TypeAttributes.Public | TypeAttributes.Class, baseType);
        // Uri has no parameterless constructor, so the probe defines one that calls Uri(string).
        var ctor = type.DefineConstructor(MethodAttributes.Public, CallingConventions.Standard, Type.EmptyTypes);
        var il = ctor.GetILGenerator();
        il.Emit(OpCodes.Ldarg_0);
        if (baseType == typeof(Uri))
        {
            il.Emit(OpCodes.Ldstr, "http://example.invalid/");
            il.Emit(OpCodes.Call, typeof(Uri).GetConstructor(new[] { typeof(string) })!);
        }
        else
        {
            il.Emit(OpCodes.Call, typeof(object).GetConstructor(Type.EmptyTypes)!);
        }

        il.Emit(OpCodes.Ret);
        type.CreateType();

        using var stream = new MemoryStream();
        builder.Save(stream);
        stream.Position = 0;

        var lines = new ConcurrentQueue<string>();
        var sawmill = new Mock<ISawmill>();
        sawmill.Setup(s => s.Error(It.IsAny<string>())).Callback<string>(m => lines.Enqueue("error: " + m));
        sawmill.Setup(s => s.Error(It.IsAny<string>(), It.IsAny<object?[]>()))
            .Callback<string, object?[]>((m, a) => lines.Enqueue("error: " + m + " " + string.Join(' ', a)));
        sawmill.Setup(s => s.Warning(It.IsAny<string>())).Callback<string>(m => lines.Enqueue("warning: " + m));

        var ok = new AssemblyTypeChecker(sawmill.Object).CheckAssembly(stream);
        return (ok, string.Join('\n', lines));
    }
}
