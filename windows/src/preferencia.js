(()=>{
 if(window!==top)return;
 const key='epic.desktop.pref.v1';
 let memory=null,done=false;
 const initial=()=>({peliculas:0,series:0,off:false});
 function read(){
  try{
   const v=JSON.parse(localStorage.getItem(key));
   if(v&&[v.peliculas,v.series].every(x=>Number.isFinite(x)&&x>=0))return v;
  }catch{}
  return memory||initial();
 }
 function write(v){memory=v;try{localStorage.setItem(key,JSON.stringify(v))}catch{}}
 window.epicPref=action=>{
  if(action==='off'||action==='on')write({...initial(),off:action==='off'});
  const v=read();
  return v.off?'Desactivado':Math.max(v.peliculas,v.series)<3||v.series===v.peliculas?'Aprendiendo':v.series>v.peliculas?'Series':'Películas';
 };
 document.addEventListener('click',e=>{
  const b=e.target.closest('button.pn-cristal');
  if(!b)return;
  const label=b.textContent.trim();
  const section=label==='Series'?'series':label==='Películas'?'peliculas':null;
  if(!section)return;
  const v=read();if(v.off)return;
  if(v.series+v.peliculas>=16){v.series=Math.floor(v.series/2);v.peliculas=Math.floor(v.peliculas/2)}
  v[section]++;write(v);
 },true);
 async function preload(){
  const status=window.epicPref(), k=status==='Series'?'series':status==='Películas'?'peliculas':null;
  const net=navigator.connection;
  if(!k||done||document.hidden||!navigator.onLine||net?.saveData||['slow-2g','2g','3g'].includes(net?.effectiveType))return;
  if(document.querySelector('#peli-pantalla')||[...document.querySelectorAll('video')].some(v=>!v.paused&&!v.ended))return;
  try{
   if(typeof pnPedir!=='function'||typeof pn==='undefined'||!pn.datos.portada||pn.datos[k]||pn.cargando[k]||pn.error[k])return;
   done=true;
   await pnPedir(k);
  }catch{}
 }
 function plan(){
  if('requestIdleCallback' in window)requestIdleCallback(preload);else setTimeout(preload,1500);
 }
 window.addEventListener('load',()=>{setTimeout(plan,5000);setTimeout(plan,15000)});
 document.addEventListener('click',e=>{if(e.target.closest('[data-tab=pelis],[data-ir=pelis]'))setTimeout(plan,2000)},true);
})();
