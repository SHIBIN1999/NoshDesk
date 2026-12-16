// NoshDesk Day 1 — "Business Setup -> Team" screen: list users and roles.
// Full PIN issuance / terminal-access management is a Day 2/3 concern; this covers the
// Day 1 requirement of listing users and roles, plus a basic "add team member" form.

import { useState, useEffect, useCallback } from 'react';
import { useAuth } from '../../auth/useAuth';
import { userService } from '../../services/setup/userService';
import { terminalService } from '../../services/setup/terminalService';
import type { TeamUser, TeamUserFormData, NoshDeskRole } from '../../types/noshdesk';
import type { Terminal } from '../../types/noshdesk';
import { getErrorMessage } from '../../utils/getErrorMessage';

const inputStyle: React.CSSProperties = {
  width: '100%',
  border: '1px solid var(--rs-neutral-300)',
  borderRadius: 'var(--rs-radius)',
  padding: '8px 12px',
  fontSize: '13px',
  color: 'var(--rs-neutral-900)',
  background: 'var(--rs-white)',
  boxSizing: 'border-box',
};

const labelStyle: React.CSSProperties = {
  display: 'block',
  fontSize: '13px',
  fontWeight: 500,
  color: 'var(--rs-neutral-900)',
  marginBottom: '4px',
};

const roleBadgeColor: Record<NoshDeskRole, string> = {
  SuperAdmin: 'var(--rs-danger)',
  Board: 'var(--rs-primary)',
  Owner: 'var(--rs-primary)',
  Manager: 'var(--rs-success)',
  Salesperson: 'var(--rs-neutral-600)',
};

const emptyForm: TeamUserFormData = { fullName: '', email: '', password: '', role: 'Salesperson' };

export default function TeamPage() {
  const { user } = useAuth();
  const canAddUser = user?.role === 'Board' || user?.role === 'Owner' || user?.role === 'SuperAdmin';

  const [users, setUsers] = useState<TeamUser[]>([]);
  const [terminals, setTerminals] = useState<Terminal[]>([]);
  const [loading, setLoading] = useState(true);
  const [pageError, setPageError] = useState('');
  const [showForm, setShowForm] = useState(false);
  const [form, setForm] = useState<TeamUserFormData>(emptyForm);
  const [submitting, setSubmitting] = useState(false);
  const [formError, setFormError] = useState('');

  const load = useCallback(async () => {
    setLoading(true);
    setPageError('');
    try {
      const [userRes, terminalRes] = await Promise.all([
        userService.getAll(),
        terminalService.getAll(true),
      ]);
      setUsers(userRes.data);
      setTerminals(terminalRes.data);
    } catch {
      setPageError('Failed to load team members. Please try again.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { load(); }, [load]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    setFormError('');
    try {
      await userService.create(form);
      setShowForm(false);
      setForm(emptyForm);
      await load();
    } catch (err: unknown) {
      setFormError(getErrorMessage(err, 'An error occurred. Please try again.'));
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div style={{ padding: '24px', maxWidth: '1000px', margin: '0 auto' }}>
      <div style={{
        background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', padding: '20px 24px',
        marginBottom: '20px', border: '1px solid var(--rs-neutral-300)',
        display: 'flex', alignItems: 'center', justifyContent: 'space-between'
      }}>
        <div>
          <h1 style={{ fontSize: '20px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: 0 }}>
            Team
          </h1>
          <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>
            Board, Owner, Manager and Salesperson users for this business
          </p>
        </div>
        {canAddUser && (
          <button onClick={() => { setForm(emptyForm); setFormError(''); setShowForm(true); }} style={{
            background: 'var(--rs-primary)', color: 'var(--rs-white)', border: 'none',
            padding: '8px 16px', borderRadius: 'var(--rs-radius)', fontSize: '13px', fontWeight: '500', cursor: 'pointer'
          }}>
            + Add Team Member
          </button>
        )}
      </div>

      {pageError && (
        <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '12px 16px', borderRadius: 'var(--rs-radius)', marginBottom: '16px', fontSize: '13px' }}>
          {pageError}
        </div>
      )}

      {loading ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>Loading team...</div>
      ) : (
        <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)', overflow: 'hidden' }}>
          <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '14px' }}>
            <thead>
              <tr style={{ background: 'var(--rs-neutral-100)', borderBottom: '1px solid var(--rs-neutral-300)' }}>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Name</th>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Email</th>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Role</th>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Primary Terminal</th>
                <th style={{ textAlign: 'left', padding: '12px 16px', color: 'var(--rs-neutral-600)', fontWeight: '500' }}>Status</th>
              </tr>
            </thead>
            <tbody>
              {users.map((u, i) => (
                <tr key={u.id} style={{ borderBottom: i < users.length - 1 ? '1px solid var(--rs-neutral-300)' : 'none' }}>
                  <td style={{ padding: '12px 16px', fontWeight: '500', color: 'var(--rs-neutral-900)' }}>{u.fullName}</td>
                  <td style={{ padding: '12px 16px', color: 'var(--rs-neutral-600)' }}>{u.email}</td>
                  <td style={{ padding: '12px 16px' }}>
                    <span style={{ fontSize: '12px', fontWeight: 500, color: roleBadgeColor[u.role], background: 'var(--rs-neutral-100)', borderRadius: '4px', padding: '2px 8px' }}>
                      {u.role}
                    </span>
                  </td>
                  <td style={{ padding: '12px 16px', color: 'var(--rs-neutral-600)' }}>{u.primaryTerminalName || '—'}</td>
                  <td style={{ padding: '12px 16px' }}>
                    <span style={{
                      fontSize: '12px', fontWeight: 500, borderRadius: '4px', padding: '2px 8px',
                      background: u.isActive ? 'var(--rs-success-bg)' : 'var(--rs-neutral-100)',
                      color: u.isActive ? 'var(--rs-success)' : 'var(--rs-neutral-600)',
                    }}>
                      {u.isActive ? 'Active' : 'Inactive'}
                    </span>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {showForm && (
        <div style={{ position: 'fixed', inset: 0, background: 'rgba(0,0,0,0.4)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 50, padding: '16px' }}>
          <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', boxShadow: '0 20px 60px rgba(0,0,0,0.2)', width: '100%', maxWidth: '440px', padding: '24px' }}>
            <h2 style={{ fontSize: '16px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: '0 0 16px 0' }}>Add Team Member</h2>
            <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}>
              {formError && (
                <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '10px 14px', borderRadius: 'var(--rs-radius)', fontSize: '13px' }}>
                  {formError}
                </div>
              )}
              <div>
                <label style={labelStyle}>Full Name *</label>
                <input required maxLength={200} value={form.fullName} onChange={e => setForm(f => ({ ...f, fullName: e.target.value }))} style={inputStyle} />
              </div>
              <div>
                <label style={labelStyle}>Email *</label>
                <input required type="email" value={form.email} onChange={e => setForm(f => ({ ...f, email: e.target.value }))} style={inputStyle} />
              </div>
              <div>
                <label style={labelStyle}>Temporary Password *</label>
                <input required minLength={6} type="password" value={form.password} onChange={e => setForm(f => ({ ...f, password: e.target.value }))} style={inputStyle} />
              </div>
              <div>
                <label style={labelStyle}>Role *</label>
                <select value={form.role} onChange={e => setForm(f => ({ ...f, role: e.target.value as NoshDeskRole }))} style={inputStyle}>
                  <option value="Salesperson">Salesperson</option>
                  <option value="Manager">Manager</option>
                  <option value="Owner">Owner</option>
                  <option value="Board">Board</option>
                </select>
              </div>
              <div>
                <label style={labelStyle}>Primary Terminal</label>
                <select value={form.primaryTerminalId ?? ''} onChange={e => setForm(f => ({ ...f, primaryTerminalId: e.target.value || undefined }))} style={inputStyle}>
                  <option value="">None</option>
                  {terminals.map(t => <option key={t.id} value={t.id}>{t.name}</option>)}
                </select>
              </div>
              <div style={{ display: 'flex', gap: '12px', justifyContent: 'flex-end', paddingTop: '8px', borderTop: '1px solid var(--rs-neutral-300)', marginTop: '4px' }}>
                <button type="button" onClick={() => setShowForm(false)} style={{ padding: '8px 16px', fontSize: '13px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', color: 'var(--rs-neutral-900)', background: 'var(--rs-white)', cursor: 'pointer' }}>
                  Cancel
                </button>
                <button type="submit" disabled={submitting} style={{ padding: '8px 16px', fontSize: '13px', border: 'none', borderRadius: 'var(--rs-radius)', color: 'var(--rs-white)', background: 'var(--rs-primary)', cursor: submitting ? 'not-allowed' : 'pointer', opacity: submitting ? 0.6 : 1 }}>
                  {submitting ? 'Saving...' : 'Create'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
