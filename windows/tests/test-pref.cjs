const vm=require('vm'),fs=require('fs'),assert=require('assert');
for(const slow of [false,true]){
 let clicks=[],calls=[],queue=[],data={};
 const st={getItem:k=>data[k],setItem:(k,v)=>data[k]=v};
 const ctx={navigator:{onLine:true,connection:{saveData:slow}},localStorage:st,document:{hidden:false,addEventListener:(k,f)=>clicks.push(f),querySelector:()=>null,querySelectorAll:()=>[]},pn:{datos:{portada:{}},cargando:{},error:{}},pnPedir:k=>calls.push(k),addEventListener:(k,f)=>f(),setTimeout:f=>queue.push(f),requestIdleCallback:f=>f()};
 ctx.window=ctx.top=ctx;vm.runInNewContext(fs.readFileSync('preferencia.js','utf8'),ctx);
 const click=()=>clicks[0]({target:{closest:()=>({textContent:'Series'})}});
 click();click();assert.equal(ctx.epicPref(),'Aprendiendo');click();assert.equal(ctx.epicPref(),'Series');
 queue.forEach(f=>f());assert.deepEqual(calls,slow?[]:['series']);
 assert.equal(ctx.epicPref('off'),'Desactivado');click();assert.equal(ctx.epicPref(),'Desactivado');assert.equal(ctx.epicPref('on'),'Aprendiendo');
 console.log('OK ahorro de datos='+slow+' solicitudes='+calls.length)
}
