using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PathologicalGames
{
	public class SpawnPoolsDict : IDictionary<string, SpawnPool>, ICollection<KeyValuePair<string, SpawnPool>>, IEnumerable<KeyValuePair<string, SpawnPool>>, IEnumerable
	{
		public delegate void OnCreatedDelegate(SpawnPool pool);

		internal Dictionary<string, OnCreatedDelegate> onCreatedDelegates = new Dictionary<string, OnCreatedDelegate>();

		private Dictionary<string, SpawnPool> _pools = new Dictionary<string, SpawnPool>();

		bool ICollection<KeyValuePair<string, SpawnPool>>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		public int Count
		{
			get
			{
				return _pools.Count;
			}
		}

		public SpawnPool this[string key]
		{
			get
			{
				try
				{
					return _pools[key];
				}
				catch (KeyNotFoundException)
				{
					throw new KeyNotFoundException(string.Format("A Pool with the name '{0}' not found. \nPools={1}", key, ToString()));
				}
			}
			set
			{
				throw new NotImplementedException("Cannot set PoolManager.Pools[key] directly. SpawnPools add themselves to PoolManager.Pools when created, so there is no need to set them explicitly. Create pools using PoolManager.Pools.Create() or add a SpawnPool component to a GameObject.");
			}
		}

		public ICollection<string> Keys
		{
			get
			{
				throw new NotImplementedException("If you need this, please request it.");
			}
		}

		public ICollection<SpawnPool> Values
		{
			get
			{
				throw new NotImplementedException("If you need this, please request it.");
			}
		}

		private bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		public void AddOnCreatedDelegate(string poolName, OnCreatedDelegate createdDelegate)
		{
			if (!onCreatedDelegates.ContainsKey(poolName))
			{
				onCreatedDelegates.Add(poolName, createdDelegate);
				Debug.Log(string.Format("Added onCreatedDelegates for pool '{0}': {1}", poolName, createdDelegate.Target));
			}
			else
			{
				Dictionary<string, OnCreatedDelegate> dictionary = new Dictionary<string, OnCreatedDelegate>();
				(dictionary = onCreatedDelegates)[poolName] = (OnCreatedDelegate)Delegate.Combine((!dictionary.ContainsKey(poolName)) ? null : dictionary[poolName], createdDelegate);
			}
		}

		public void RemoveOnCreatedDelegate(string poolName, OnCreatedDelegate createdDelegate)
		{
			if (!onCreatedDelegates.ContainsKey(poolName))
			{
				throw new KeyNotFoundException("No OnCreatedDelegates found for pool name '" + poolName + "'.");
			}
			Dictionary<string, OnCreatedDelegate> dictionary = new Dictionary<string, OnCreatedDelegate>();
			(dictionary = onCreatedDelegates)[poolName] = (OnCreatedDelegate)Delegate.Combine((!dictionary.ContainsKey(poolName)) ? null : dictionary[poolName], createdDelegate);
		}

		public SpawnPool Create(string poolName)
		{
			return new GameObject(poolName + "Pool").AddComponent<SpawnPool>();
		}

		public SpawnPool Create(string poolName, GameObject owner)
		{
			if (!assertValidPoolName(poolName))
			{
				return null;
			}
			string name = owner.gameObject.name;
			try
			{
				owner.gameObject.name = poolName;
				return owner.AddComponent<SpawnPool>();
			}
			finally
			{
				owner.gameObject.name = name;
			}
		}

		private bool assertValidPoolName(string poolName)
		{
			string text = poolName.Replace("Pool", string.Empty);
			if (text != poolName)
			{
				Debug.LogWarning(string.Format("'{0}' has the word 'Pool' in it. This word is reserved for GameObject defaul naming. The pool name has been changed to '{1}'", poolName, text));
				poolName = text;
			}
			if (ContainsKey(poolName))
			{
				Debug.Log(string.Format("A pool with the name '{0}' already exists", poolName));
				return false;
			}
			return true;
		}

		public override string ToString()
		{
			string[] array = new string[_pools.Count];
			_pools.Keys.CopyTo(array, 0);
			return string.Format("[{0}]", string.Join(", ", array));
		}

		public bool Destroy(string poolName)
		{
			SpawnPool value;
			if (!_pools.TryGetValue(poolName, out value))
			{
				Debug.LogError(string.Format("PoolManager: Unable to destroy '{0}'. Not in PoolManager", poolName));
				return false;
			}
			UnityEngine.Object.Destroy(value.gameObject);
			_pools.Remove(value.poolName);
			return true;
		}

		public void DestroyAll()
		{
			foreach (KeyValuePair<string, SpawnPool> pool in _pools)
			{
				Debug.Log("DESTROYING: " + pool.Value.gameObject.name);
				UnityEngine.Object.Destroy(pool.Value.gameObject);
			}
			_pools.Clear();
		}

		internal void Add(SpawnPool spawnPool)
		{
			if (ContainsKey(spawnPool.poolName))
			{
				Debug.LogError(string.Format("A pool with the name '{0}' already exists. This should only happen if a SpawnPool with this name is added to a scene twice.", spawnPool.poolName));
				return;
			}
			_pools.Add(spawnPool.poolName, spawnPool);
			if (onCreatedDelegates.ContainsKey(spawnPool.poolName))
			{
				onCreatedDelegates[spawnPool.poolName](spawnPool);
			}
		}

		public void Add(string key, SpawnPool value)
		{
			throw new NotImplementedException("SpawnPools add themselves to PoolManager.Pools when created, so there is no need to Add() them explicitly. Create pools using PoolManager.Pools.Create() or add a SpawnPool component to a GameObject.");
		}

		internal bool Remove(SpawnPool spawnPool)
		{
			if (!ContainsValue(spawnPool) & Application.isPlaying)
			{
				Debug.LogError(string.Format("PoolManager: Unable to remove '{0}'. Pool not in PoolManager", spawnPool.poolName));
				return false;
			}
			_pools.Remove(spawnPool.poolName);
			return true;
		}

		public bool Remove(string poolName)
		{
			throw new NotImplementedException("SpawnPools can only be destroyed, not removed and kept alive outside of PoolManager. There are only 2 legal ways to destroy a SpawnPool: Destroy the GameObject directly, if you have a reference, or use PoolManager.Destroy(string poolName).");
		}

		public bool ContainsKey(string poolName)
		{
			return _pools.ContainsKey(poolName);
		}

		public bool ContainsValue(SpawnPool pool)
		{
			return _pools.ContainsValue(pool);
		}

		public bool TryGetValue(string poolName, out SpawnPool spawnPool)
		{
			return _pools.TryGetValue(poolName, out spawnPool);
		}

		public bool Contains(KeyValuePair<string, SpawnPool> item)
		{
			throw new NotImplementedException("Use PoolManager.Pools.ContainsKey(string poolName) or PoolManager.Pools.ContainsValue(SpawnPool pool) instead.");
		}

		public void Add(KeyValuePair<string, SpawnPool> item)
		{
			throw new NotImplementedException("SpawnPools add themselves to PoolManager.Pools when created, so there is no need to Add() them explicitly. Create pools using PoolManager.Pools.Create() or add a SpawnPool component to a GameObject.");
		}

		public void Clear()
		{
			throw new NotImplementedException("Use PoolManager.Pools.DestroyAll() instead.");
		}

		private void CopyTo(KeyValuePair<string, SpawnPool>[] array, int arrayIndex)
		{
			throw new NotImplementedException("PoolManager.Pools cannot be copied");
		}

		void ICollection<KeyValuePair<string, SpawnPool>>.CopyTo(KeyValuePair<string, SpawnPool>[] array, int arrayIndex)
		{
			throw new NotImplementedException("PoolManager.Pools cannot be copied");
		}

		public bool Remove(KeyValuePair<string, SpawnPool> item)
		{
			throw new NotImplementedException("SpawnPools can only be destroyed, not removed and kept alive outside of PoolManager. There are only 2 legal ways to destroy a SpawnPool: Destroy the GameObject directly, if you have a reference, or use PoolManager.Destroy(string poolName).");
		}

		public IEnumerator<KeyValuePair<string, SpawnPool>> GetEnumerator()
		{
			return _pools.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return _pools.GetEnumerator();
		}
	}
}
