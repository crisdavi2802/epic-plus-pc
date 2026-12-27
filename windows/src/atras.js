(()=>{
 if(window!==top)return;
 const trail=[];
 const active=()=>document.querySelector('.pestana.on[data-tab]')?.dataset.tab;
 let last=active();
 const track=()=>{
   const next=active();
   if(!next||next===last)return;
   if(last)trail.push(last);
   if(trail.length>60)trail.shift();
   last=next;
 };
 document.addEventListener('DOMContentLoaded',()=>{
   track();
   new MutationObserver(track).observe(document.body,{subtree:true,attributes:true,attributeFilter:['class'],childList:true});
 });
 const click=(...selectors)=>{
   for(const selector of selectors){
     const b=Array.from(document.querySelectorAll(selector)).reverse().find(x=>!x.disabled&&x.getClientRects().length&&getComputedStyle(x).visibility!=='hidden');
     if(b){b.click();return true;}
   }
   return false;
 };
 let previous=-1000;
 window.epicBack=()=>{
   if(performance.now()-previous<200)return true;
   previous=performance.now();
   if(click('#peli-pantalla .rep-panel .rep-x','#peli-pantalla .rep-atras','#peli-pantalla .cerrar','.volver-caja','.pn-atras','#pn-volver','button[aria-label=Volver]','button[aria-label=Atrás]'))return true;
   track();
   if(!last)return false;
   let dest=trail.pop();
   if(!dest&&last!=='inicio')dest='inicio';
   if(!dest)return true;
   const btn=Array.from(document.querySelectorAll('.pestana[data-tab]')).find(b=>b.dataset.tab===dest&&!b.hidden);
   if(!btn)return false;
   last=dest;btn.click();return true;
 };
 window.addEventListener('keydown',e=>{
   if(e.key!=='Escape'||document.fullscreenElement||document.querySelector('dialog[open],[aria-modal=true]'))return;
   if(e.repeat||window.epicBack()){e.preventDefault();e.stopImmediatePropagation();}
 },true);
})();
