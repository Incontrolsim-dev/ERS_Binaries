using System;
using System.Collections.Generic;
using System.Text;

namespace Ers
{
    /// <summary>
    /// Indicates that a struct or interface is non-copyable. This attribute can be used to prevent accidental copying of structs or
    /// interfaces that are intended to be used as references or handles to resources, ensuring that they are only passed by reference and
    /// not duplicated.
    /// </summary>
    [AttributeUsage(AttributeTargets.Struct | AttributeTargets.Interface | AttributeTargets.GenericParameter)]
    public class NonCopyableAttribute : Attribute
    {
    }
}
