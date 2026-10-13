using System.Collections.Generic;
using UnityEngine;

// The native CSG plugin and the serialized mesh descriptions identify objects with plain ints,
// so an EntityId has to be squeezed into an int here. EntityId no longer converts to int, so the
// raw data is truncated, and a lookup remembers the full EntityId for the trip back.
public static class CSGEntityIds
{
	static readonly Dictionary<int, EntityId> s_Known = new Dictionary<int, EntityId>();

	public static int GetEntityIdAsInt(this Object obj)
	{
		var entityId = obj.GetEntityId();
		var id = unchecked((int)EntityId.ToULong(entityId));
		s_Known[id] = entityId;
		return id;
	}

	public static EntityId FromInt(int id)
	{
		if (s_Known.TryGetValue(id, out var entityId))
			return entityId;
		return EntityId.FromULong(unchecked((uint)id));
	}
}
