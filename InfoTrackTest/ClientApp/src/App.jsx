import { useState, useEffect } from 'react'
import './index.css'

async function fetchJson(url, options) {
  const res = await fetch(url, { headers: { 'Content-Type': 'application/json' }, ...options })
  if (!res.ok) throw new Error(res.statusText)
  return res.json()
}

export default function App() {
  const [locations, setLocations] = useState([])
  const [selected, setSelected] = useState(new Set())
  const [searching, setSearching] = useState(false)
  const [error, setError] = useState('')
  const [results, setResults] = useState([])

  useEffect(() => {
    fetchJson('/api/locations').then(locs => {
      setLocations(locs)
      setSelected(new Set(locs))
    })
  }, [])

  const toggle = (loc) =>
    setSelected(prev => {
      const next = new Set(prev)
      next.has(loc) ? next.delete(loc) : next.add(loc)
      return next
    })

  const search = async () => {
    setSearching(true)
    setError('')
    try {
      const r = await fetchJson('/api/search', {
        method: 'POST',
        body: JSON.stringify({ locations: Array.from(selected) }),
      })
      setResults(r)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Something went wrong')
    } finally {
      setSearching(false)
    }
  }

  const byLocation = Array.from(new Set(results.map(r => r.location))).map(loc => ({
    location: loc,
    solicitors: results.filter(r => r.location === loc),
  }))

  return (
    <div>
      <h1>Conveyancing Solicitor Search</h1>

      <p>Select locations to search:</p>
      {locations.map(loc => (
        <label key={loc} style={{ marginRight: 16 }}>
          <input type="checkbox" checked={selected.has(loc)} onChange={() => toggle(loc)} />
          {' '}{loc}
        </label>
      ))}

      <br /><br />
      <button className="btn" onClick={search} disabled={searching || selected.size === 0}>
        {searching && <span className="spinner" />}
        Search
      </button>
      {error && <p style={{ color: 'red' }}>{error}</p>}

      {results.length > 0 && (
        <div>
          <h2>Results</h2>
          <p>
            {results.length} solicitors found.{' '}
            {results.filter(r => r.phone).length} have a phone number,{' '}
            {results.filter(r => r.website).length} have a website.
          </p>

          {byLocation.map(({ location, solicitors }) => (
            <div key={location}>
              <h3>{location} ({solicitors.length})</h3>
              <table>
                <thead>
                  <tr>
                    <th>Firm</th>
                    <th>Address</th>
                    <th>Phone</th>
                    <th>Website</th>
                  </tr>
                </thead>
                <tbody>
                  {solicitors.map(s => (
                    <tr key={s.id}>
                      <td>
                        {s.logo && <img src={s.logo} alt={s.name} style={{ height: 32, objectFit: 'contain', verticalAlign: 'middle', marginRight: 8 }} />}
                        {s.name || '—'}
                      </td>
                      <td>{s.address || '—'}</td>
                      <td>{s.phone || '—'}</td>
                      <td>{s.website ? <a href={s.website} target="_blank" rel="noreferrer">Visit</a> : '—'}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          ))}
        </div>
      )}
    </div>
  )
}
