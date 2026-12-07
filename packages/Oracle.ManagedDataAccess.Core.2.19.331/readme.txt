Oracle.ManagedDataAccess.Core NuGet Package 2.19.331 README
===========================================================
Release Notes: Oracle Data Provider for .NET Core

November 2026

This provider supports .NET 8 and 9.

This document provides information that supplements the Oracle Data Provider for .NET (ODP.NET) documentation.

Bug Fixes in Oracle.ManagedDataAccess.Core NuGet Package 2.19.331
=================================================================
Bug 40197908 - ORACLEDECIMAL(DECIMAL) CONSTRUCTOR LOSES PRECISION WITH .NET 11 RUNTIME
Bug 40220704 - ORACLEINTERVALDS(DOUBLE) AND ORACLETIMSTAMP.ADDSECONDS(DOUBLE) LOSES PRECISION WITH .NET 11 RUNTIME
Bug 40254994 - DECIMAL PARAMETER VALUES LOSE PRECISION WHEN BOUND AS ORACLEDBTYPE ENUMS BINARYDOUBLE, BINARYFLOAT, DOUBLE, OR INTERVALDS WITH .NET 11 RUNTIME

Known Issues and Limitations
============================
1) BindToDirectory throws NullReferenceException on Linux when LdapConnection AuthType is Anonymous

https://github.com/dotnet/runtime/issues/61683

This issue is observed when using System.DirectoryServices.Protocols, version 6.0.0.
To workaround the issue, use System.DirectoryServices.Protocols, version 5.0.1.

 Copyright (c) 2021, 2027, Oracle and/or its affiliates. 
