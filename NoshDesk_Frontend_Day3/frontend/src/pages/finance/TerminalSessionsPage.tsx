// NoshDesk Day 3 — "Operations -> Finance -> Terminal Sessions" (spec §5, §12).

import { useState, useEffect, useCallback } from 'react';
import { terminalSessionService } from '../../services/finance/terminalSessionService';
import { terminalService } from '../../services/setup/terminalService';
import type { TerminalSession } from '../../types/noshdeskDay3';
import type { Terminal } from '../../types/noshdesk';
import { getErrorMessage } from '../../utils/getErrorMessage';

const inputStyle: React.CSSProperties = {
  width: '100%', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)',
  padding: '8px 12px', fontSize: '13px', color: 'var(--rs-neutral-900)', background: 'var(--rs-white)', boxSizing: 'border-box',
};
const labelStyle: React.CSSProperties = {
  display: 'block', fontSize: '13px', fontWeight: 500, color: 'var(--rs-neutral-900)', marginBottom: '4px',
};

type Modal = { mode: 'open' } | { mode: 'close'; session: TerminalSession } | null;

export default function TerminalSessionsPage() {
  const [sessions, setSessions] = useState<TerminalSession[]>([]);
  const [terminals, setTerminals] = useState<Terminal[]>([]);
  const [loading, setLoading] = useState(true);
  const [pageError, setPageError] = useState('');
  const [modal, setModal] = useState<Modal>(null);
  const [openTerminalId, setOpenTerminalId] = useState('');
  const [openingFloat, setOpeningFloat] = useState(0);
  const [countedCash, setCountedCash] = useState(0);
  const [closingNote, setClosingNote] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [formError, setFormError] = useState('');

  const load = useCallback(async () => {
    setLoading(true);
    setPageError('');
    try {
      const [sessionsRes, terminalsRes] = await Promise.all([
        terminalSessionService.getAll({ currentOnly: false }),
        terminalService.getAll(true),
      ]);
      setSessions(sessionsRes.data);
      setTerminals(terminalsRes.data);
    } catch {
      setPageError('Failed to load terminal sessions. Please try again.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { load(); }, [load]);

  const openTerminalsAvailable = terminals.filter(t =>
    t.type !== 'CentralWarehouse' && !sessions.some(s => s.terminalId === t.id && s.status === 'Open'));

  const openModal = () => { setOpenTerminalId(openTerminalsAvailable[0]?.id ?? ''); setOpeningFloat(0); setFormError(''); setModal({ mode: 'open' }); };
  const closeModal = (session: TerminalSession) => { setCountedCash(session.expectedCash); setClosingNote(''); setFormError(''); setModal({ mode: 'close', session }); };

  const handleOpen = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    setFormError('');
    try {
      await terminalSessionService.open({ terminalId: openTerminalId, openingFloat });
      setModal(null);
      await load();
    } catch (err: unknown) {
      setFormError(getErrorMessage(err, 'Failed to open session.'));
    } finally {
      setSubmitting(false);
    }
  };

  const handleClose = async (e: React.FormEvent) => {
    e.preventDefault();
    if (modal?.mode !== 'close') return;
    setSubmitting(true);
    setFormError('');
    try {
      await terminalSessionService.close({ terminalSessionId: modal.session.id, countedCash, closingNote: closingNote || undefined });
      setModal(null);
      await load();
    } catch (err: unknown) {
      setFormError(getErrorMessage(err, 'Failed to close session.'));
    } finally {
      setSubmitting(false);
    }
  };

  const closeDifference = modal?.mode === 'close' ? Math.round((countedCash - modal.session.expectedCash) * 100) / 100 : 0;

  return (
    <div style={{ padding: '24px', maxWidth: '1100px', margin: '0 auto' }}>
      <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', padding: '20px 24px', marginBottom: '20px', border: '1px solid var(--rs-neutral-300)', display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
        <div>
          <h1 style={{ fontSize: '20px', fontWeight: '600', color: 'var(--rs-neutral-900)', margin: 0 }}>Terminal Sessions</h1>
          <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', margin: '4px 0 0 0' }}>
            Open a cash session before selling at a physical terminal; close it at end of day to reconcile.
          </p>
        </div>
        <button onClick={openModal} disabled={openTerminalsAvailable.length === 0}
          style={{ background: 'var(--rs-primary)', color: 'var(--rs-white)', border: 'none', padding: '8px 16px', borderRadius: 'var(--rs-radius)', fontSize: '13px', fontWeight: '500', cursor: openTerminalsAvailable.length === 0 ? 'not-allowed' : 'pointer', opacity: openTerminalsAvailable.length === 0 ? 0.5 : 1 }}>
          + Open Session
        </button>
      </div>

      {pageError && (
        <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '12px 16px', borderRadius: 'var(--rs-radius)', marginBottom: '16px', fontSize: '13px' }}>
          {pageError}
        </div>
      )}

      {loading ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>Loading...</div>
      ) : sessions.length === 0 ? (
        <div style={{ textAlign: 'center', padding: '64px', color: 'var(--rs-neutral-600)' }}>No terminal sessions yet.</div>
      ) : (
        <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', border: '1px solid var(--rs-neutral-300)', overflow: 'hidden' }}>
          <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '13px' }}>
            <thead>
              <tr style={{ background: 'var(--rs-neutral-100)', borderBottom: '1px solid var(--rs-neutral-300)' }}>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Terminal</th>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Date</th>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Opened By</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Opening Float</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Cash In</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Cash Out</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Expected</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Counted</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Difference</th>
                <th style={{ textAlign: 'left', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>Status</th>
                <th style={{ textAlign: 'right', padding: '10px 14px', color: 'var(--rs-neutral-600)' }}></th>
              </tr>
            </thead>
            <tbody>
              {sessions.map((s, i) => (
                <tr key={s.id} style={{ borderBottom: i < sessions.length - 1 ? '1px solid var(--rs-neutral-300)' : 'none' }}>
                  <td style={{ padding: '10px 14px', fontWeight: 600, color: 'var(--rs-neutral-900)' }}>{s.terminalName}</td>
                  <td style={{ padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>{s.businessDate}</td>
                  <td style={{ padding: '10px 14px', color: 'var(--rs-neutral-600)' }}>{s.openedByName ?? '—'}</td>
                  <td style={{ padding: '10px 14px', textAlign: 'right' }}>₹{s.openingFloat.toFixed(2)}</td>
                  <td style={{ padding: '10px 14px', textAlign: 'right' }}>₹{s.cashIn.toFixed(2)}</td>
                  <td style={{ padding: '10px 14px', textAlign: 'right' }}>₹{s.cashOut.toFixed(2)}</td>
                  <td style={{ padding: '10px 14px', textAlign: 'right', fontWeight: 600 }}>₹{s.expectedCash.toFixed(2)}</td>
                  <td style={{ padding: '10px 14px', textAlign: 'right' }}>{s.countedCash != null ? `₹${s.countedCash.toFixed(2)}` : '—'}</td>
                  <td style={{ padding: '10px 14px', textAlign: 'right', color: s.difference ? (s.difference === 0 ? 'var(--rs-success)' : 'var(--rs-danger)') : 'var(--rs-neutral-600)' }}>
                    {s.difference != null ? `₹${s.difference.toFixed(2)}` : '—'}
                  </td>
                  <td style={{ padding: '10px 14px' }}>
                    <span style={{ fontSize: '11px', fontWeight: 600, padding: '2px 8px', borderRadius: '10px', background: s.status === 'Open' ? 'var(--rs-success-bg)' : 'var(--rs-neutral-100)', color: s.status === 'Open' ? 'var(--rs-success)' : 'var(--rs-neutral-600)' }}>
                      {s.status}
                    </span>
                  </td>
                  <td style={{ padding: '10px 14px', textAlign: 'right' }}>
                    {s.status === 'Open' && (
                      <button onClick={() => closeModal(s)} style={{ color: 'var(--rs-primary)', background: 'none', border: 'none', fontSize: '13px', fontWeight: 500, cursor: 'pointer' }}>
                        Close
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {modal?.mode === 'open' && (
        <div style={{ position: 'fixed', inset: 0, background: 'rgba(0,0,0,0.4)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 50, padding: '16px' }}>
          <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', width: '100%', maxWidth: '400px', padding: '24px' }}>
            <h2 style={{ fontSize: '16px', fontWeight: 600, margin: '0 0 16px 0', color: 'var(--rs-neutral-900)' }}>Open Session</h2>
            <form onSubmit={handleOpen} style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}>
              {formError && <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '10px 14px', borderRadius: 'var(--rs-radius)', fontSize: '13px' }}>{formError}</div>}
              <div>
                <label style={labelStyle}>Terminal *</label>
                <select required value={openTerminalId} onChange={e => setOpenTerminalId(e.target.value)} style={inputStyle}>
                  {openTerminalsAvailable.map(t => <option key={t.id} value={t.id}>{t.name}</option>)}
                </select>
              </div>
              <div>
                <label style={labelStyle}>Opening Float (₹) *</label>
                <input required type="number" min={0} step={0.01} value={openingFloat} onChange={e => setOpeningFloat(Number(e.target.value) || 0)} style={inputStyle} />
              </div>
              <div style={{ display: 'flex', gap: '12px', justifyContent: 'flex-end', paddingTop: '8px', borderTop: '1px solid var(--rs-neutral-300)' }}>
                <button type="button" onClick={() => setModal(null)} style={{ padding: '8px 16px', fontSize: '13px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', background: 'var(--rs-white)', cursor: 'pointer' }}>Cancel</button>
                <button type="submit" disabled={submitting || !openTerminalId} style={{ padding: '8px 16px', fontSize: '13px', border: 'none', borderRadius: 'var(--rs-radius)', color: 'var(--rs-white)', background: 'var(--rs-primary)', cursor: 'pointer', opacity: submitting ? 0.6 : 1 }}>
                  {submitting ? 'Opening...' : 'Open Session'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {modal?.mode === 'close' && (
        <div style={{ position: 'fixed', inset: 0, background: 'rgba(0,0,0,0.4)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 50, padding: '16px' }}>
          <div style={{ background: 'var(--rs-white)', borderRadius: 'var(--rs-radius)', width: '100%', maxWidth: '400px', padding: '24px' }}>
            <h2 style={{ fontSize: '16px', fontWeight: 600, margin: '0 0 4px 0', color: 'var(--rs-neutral-900)' }}>Close Session — {modal.session.terminalName}</h2>
            <p style={{ fontSize: '13px', color: 'var(--rs-neutral-600)', margin: '0 0 16px 0' }}>Expected Cash: <strong>₹{modal.session.expectedCash.toFixed(2)}</strong></p>
            <form onSubmit={handleClose} style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}>
              {formError && <div style={{ background: 'var(--rs-danger-bg)', border: '1px solid var(--rs-danger)', color: 'var(--rs-danger)', padding: '10px 14px', borderRadius: 'var(--rs-radius)', fontSize: '13px' }}>{formError}</div>}
              <div>
                <label style={labelStyle}>Counted Cash (₹) *</label>
                <input required type="number" min={0} step={0.01} value={countedCash} onChange={e => setCountedCash(Number(e.target.value) || 0)} style={inputStyle} />
              </div>
              <div style={{ fontSize: '13px', color: closeDifference === 0 ? 'var(--rs-success)' : 'var(--rs-danger)' }}>
                Difference: ₹{closeDifference.toFixed(2)} {closeDifference !== 0 && '— a note is required'}
              </div>
              {closeDifference !== 0 && (
                <div>
                  <label style={labelStyle}>Closing Note *</label>
                  <textarea required rows={2} value={closingNote} onChange={e => setClosingNote(e.target.value)} style={{ ...inputStyle, resize: 'vertical' }} />
                </div>
              )}
              <div style={{ display: 'flex', gap: '12px', justifyContent: 'flex-end', paddingTop: '8px', borderTop: '1px solid var(--rs-neutral-300)' }}>
                <button type="button" onClick={() => setModal(null)} style={{ padding: '8px 16px', fontSize: '13px', border: '1px solid var(--rs-neutral-300)', borderRadius: 'var(--rs-radius)', background: 'var(--rs-white)', cursor: 'pointer' }}>Cancel</button>
                <button type="submit" disabled={submitting} style={{ padding: '8px 16px', fontSize: '13px', border: 'none', borderRadius: 'var(--rs-radius)', color: 'var(--rs-white)', background: 'var(--rs-primary)', cursor: 'pointer', opacity: submitting ? 0.6 : 1 }}>
                  {submitting ? 'Closing...' : 'Close Session'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
