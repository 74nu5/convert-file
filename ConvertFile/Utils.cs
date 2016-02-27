// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Utils.cs" company="Tanuscorp">
//   T@nu$ - 2015
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace ConvertFile
{
    #region Usings

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    #endregion

    /// <summary>The utils.</summary>
    public static class Utils
    {
        #region Méthodes publiques statiques

        /// <summary>The types implementing interface.</summary>
        /// <param name="desiredType">The desired type.</param>
        /// <returns>The <see cref="IEnumerable&lt;Type&gt;"/>.</returns>
        /// <exception cref="InvalidOperationException">The current type is not a generic type.That is,<see cref="P:System.Type.IsGenericType"/> returns false.</exception>
        /// <exception cref="NotSupportedException">The invoked method is not supported in the base class.Derived classes must
        ///     provide an implementation.</exception>
        /// <exception cref="TargetInvocationException">A static initializer is invoked and throws an exception. </exception>
        /// <exception cref="AppDomainUnloadedException">La tentative d'opération est en cours sur un domaine d'application non
        /// chargé.</exception>
        public static IEnumerable<Type> TypesImplementingInterface(Type desiredType)
        {
            return AppDomain.CurrentDomain.GetAssemblies().SelectMany(assembly => assembly.GetTypes()).Where(type => DoesTypeSupportInterface(type, desiredType) && !type.IsInterface);
        }

        #endregion

        #region Méthodes privées statiques

        /// <summary>The does type support interface.</summary>
        /// <param name="type">The type.</param>
        /// <param name="inter">The inter.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        /// <exception cref="TargetInvocationException">A static initializer is invoked and throws an exception. </exception>
        /// <exception cref="InvalidOperationException">The current type is not a generic type.That is,<see cref="P:System.Type.IsGenericType"/> returns false.</exception>
        /// <exception cref="NotSupportedException">The invoked method is not supported in the base class.Derived classes must
        /// provide an implementation.</exception>
        private static bool DoesTypeSupportInterface(Type type, Type inter)
        {
            return inter.IsAssignableFrom(type) || type.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == inter);
        }

        #endregion
    }
}