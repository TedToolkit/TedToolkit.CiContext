// -----------------------------------------------------------------------
// <copyright file="GitLabServerProtocol.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.GitLab;

/// <summary>
/// Identifies the GitLab server protocol.
/// </summary>
public enum GitLabServerProtocol
{
    /// <summary>
    /// The server uses HTTP.
    /// </summary>
    [CiEnumValue("http")]
    HTTP = 0,

    /// <summary>
    /// The server uses HTTPS.
    /// </summary>
    [CiEnumValue("https")]
    HTTPS = 1,
}