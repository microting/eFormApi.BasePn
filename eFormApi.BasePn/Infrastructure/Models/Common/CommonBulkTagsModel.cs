// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eFormApi.BasePn.Infrastructure.Models.Common;

using System.Collections.Generic;

public class CommonBulkTagsModel
{
	public List<string> TagNames { set; get; }
		= new();
}